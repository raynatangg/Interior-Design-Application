using FishNet;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using MixedReality.Toolkit.Input;
using MixedReality.Toolkit.SpatialManipulation;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DrawModule : NetworkBehaviour
{
    public enum handModes
    {
        interact,
        drawing,
        erasing
    }

    public handModes currentHandMode;
    public Material lineMaterial;
    public float lineWidth = 0.01f;

    [SerializeField] private GameObject lineDrawPrefab;
    [SerializeField] private ColorChanging colorChangingScript;
    [SerializeField] private LayerMask deleteLayer;
    [SerializeField] private PlayerScript playerScript;

    private ObjectManipulator manipulationScript;
    private PinchTracker pinching;
    [SyncVar] private GameObject curline;
    private Transform indexFinger;
    private Transform leftHandClosePoint;
    private Transform rightHandClosePoint;
    private LineRenderer lineRenderer;
    private List<Vector3> pos = new List<Vector3>();
    private bool isColorChosen = false;
    private bool wasPinchingLastFrame = false;

    private List<LineRenderer> colorlineRenderers = new List<LineRenderer>();
    private List<Color> lineColors = new List<Color>();
    [SerializeField] private Color previousColor;
    private Vector3 previousPosition;
    //[SerializeField] GameObject TestConnection;

    [SyncObject]
    private readonly SyncList<Vector3> syncLinePoints = new SyncList<Vector3>();

    private Dictionary<LineRenderer, NetworkConnection> lineOwners = new Dictionary<LineRenderer, NetworkConnection>();

    // Start is called before the first frame update
    private void Start()
    {

    }

    public override void OnStartClient()
    {
        if (!IsOwner)
        {
            GetComponent<DrawModule>().enabled = false;
            return;
        }

        base.OnStartClient();

        pinching = GetComponent<PinchTracker>();
        playerScript = GetComponent<PlayerScript>();
        SyncList<Vector3>.SyncListChanged onSyncLinePointsChanged = OnSyncLinePointsChanged;
        syncLinePoints.OnChange += onSyncLinePointsChanged;
        if (curline != null)
            previousPosition = curline.transform.position;
        CacheHandPoints();

        //TestConnection.SetActive(true);
    }

    private void OnSyncLinePointsChanged(SyncListOperation op, int index, Vector3 oldItem, Vector3 newItem, bool asServer)
    {
        if (op == SyncListOperation.Add)
        {
            //Handle the addition of newItem at index.
            UpdateLineRenderer();
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        //Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);
        Vector3 handPosition = GetHandPosition();
        bool currentlyPinching = IsPinching();

        //if (IsClient && !IsOwner) 
        //{
        //    TransferOwnershipToClient(InstanceFinder.ClientManager.Connection);
        //}

        TypeOfState playerState = playerScript.currentState;
        switch (playerState)
        {
            case TypeOfState.Drawing:
                currentHandMode = handModes.drawing;
                //if (curline != null)
                //{
                //    // Ensure the object manipulator on the current line is disabled
                var manipulator = curline.GetComponent<ObjectManipulator>();
                /*if (manipulator != null)*/manipulator.enabled = false;
                //}
                DisableObjectManipulators();
                if (currentlyPinching && !wasPinchingLastFrame)
                {
                    Debug.LogError("Start");
                    // Start drawing
                    RequestDrawServerRpc(handPosition, true, false);
                }
                else if (!currentlyPinching && wasPinchingLastFrame)
                {
                    Debug.LogError("End");
                    // End drawing
                    RequestDrawServerRpc(handPosition, false, true);
                }
                else if (currentlyPinching)
                {
                    Debug.LogError("Continue");
                    // Continue drawing
                    RequestDrawServerRpc(handPosition, false, false);
                }
                break;
            case TypeOfState.Deleting:
                currentHandMode = handModes.erasing;
                DisableObjectManipulators();
                break;
            // Handle other states as needed
            default:
                currentHandMode = handModes.interact;
                EnableObjectManipulators();
                //if (HasLineMoved())
                //{
                //    Vector3 newPosition = curline.transform.position;
                //    // Send the new position to the server
                //    SendLineMovementServerRpc(newPosition);
                //}
                break;
        }
        wasPinchingLastFrame = currentlyPinching; // Track pinching status across frames

    }

    private void UpdateLineRenderer()
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = syncLinePoints.Count;
            lineRenderer.SetPositions(syncLinePoints.ToArray());
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void TransferOwnershipToClient(NetworkConnection conn)
    {
        NetworkObject netObj = GetComponent<NetworkObject>();

        if (netObj != null)
        {
            if (netObj.IsServer)
            {
                netObj.GiveOwnership(conn);
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestDrawServerRpc(Vector3 position, bool isStarting, bool isEnding)
    {
        if (isStarting)
        {
            StartDrawClientRpc(position, Owner);
        }
        else if (isEnding)
        {
            UpdateDrawEndClientRpc(position);
        }
        else
        {
            UpdateDrawClientRpc(position);
        }
    }

    private bool IsLocalPlayer(NetworkConnection playerConn)
    {
        bool isLocal = playerConn == InstanceFinder.ClientManager.Connection;
        Debug.LogError($"IsLocalPlayer check: {isLocal} (PlayerConn: {playerConn}, LocalConn: {InstanceFinder.ClientManager.Connection})");
        return isLocal;
    }
    

    [ObserversRpc]
    private void StartDrawClientRpc(Vector3 position, NetworkConnection playerConn)
    {
        curline = Instantiate(lineDrawPrefab);
        //InstanceFinder.ServerManager.Spawn(curline);
        ServerManager.Spawn(curline);

        lineRenderer = curline.GetComponent<LineRenderer>();
        lineRenderer.material.color = previousColor; // Set the color for the new line (added)
        manipulationScript = curline.GetComponent<ObjectManipulator>();
        manipulationScript.enabled = false;

        // Set the initial color of the line when it starts drawing
        ApplyCurrentDrawingColor(lineRenderer, playerConn);


        curline.SetActive(true);
        Vector3 localPosition = curline.transform.InverseTransformPoint(position);
        lineRenderer.positionCount = 1;
        lineRenderer.SetPosition(0, localPosition);

        //colorlineRenderers.Add(lineRenderer);
        lineOwners[lineRenderer] = playerConn;
    }

    [ObserversRpc]
    private void UpdateDrawClientRpc(Vector3 position)
    {
        if (curline != null /*&& lineRenderer != null*/)
        {
            Vector3 localPosition = curline.transform.InverseTransformPoint(position);
            // Update the color for each segment drawn
            ApplyCurrentDrawingColor(lineRenderer, lineOwners[lineRenderer]);

            lineRenderer.positionCount += 1;
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, localPosition);
            curline.SetActive(true);
        }
    }

    [ObserversRpc]
    private void UpdateDrawEndClientRpc(Vector3 position)
    {
        if (curline != null /*&& lineRenderer != null*/)
        {
            curline.SetActive(true);
            // Finalize the drawing
            BoxCollider boxCollider = curline.GetComponent<BoxCollider>();
            if (boxCollider != null)
            {
                // Set the collider size and position based on the drawn line
                boxCollider.size = Vector3.zero;
                Bounds bounds = new Bounds(lineRenderer.GetPosition(0), Vector3.zero);
                for (int i = 0; i < lineRenderer.positionCount; i++)
                {
                    bounds.Encapsulate(lineRenderer.GetPosition(i));
                }
                boxCollider.size = bounds.size;
                boxCollider.isTrigger = true;
                boxCollider.center = bounds.center;
            }
        }
    }

    private void Interact()
    {
        EnableObjectManipulators();
        //playerScript.StealOwner();
    }

    private void Delete(Vector3 handPosition)
    {
        // Check if the current state is set to deleting.
        if (currentHandMode == handModes.erasing)
        {
            // Check if a pinch gesture is detected.
            if (IsPinching())
            {
                // Perform a sphere overlap check at the hand position.
                Collider[] colliders = Physics.OverlapSphere(handPosition, 0.01f, deleteLayer);
                foreach (Collider collider in colliders)
                {
                    // Check if the collided object is part of the line objects.
                    LineRenderer lineRenderer = collider.GetComponent<LineRenderer>();
                    if (lineRenderer != null)
                    {
                        // Request to delete the line object from the server.
                        RequestDeleteServerRpc(collider.gameObject);
                    }
                }
            }
        }
    }


    private bool IsPinching()
    {
        // Check if the PinchTest component exists and if a pinch is detected
        return pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus);
    }


    [ServerRpc(RequireOwnership = false)]
    private void RequestDeleteServerRpc(GameObject objectToDelete)
    {

        // Server validates and deletes the object
        if (objectToDelete != null)
        {
            // Assumes objectToDelete is a networked object managed by FishNet
            InstanceFinder.ServerManager.Despawn(objectToDelete);
            // Despawn handles networked deletion, removing the object across all clients
        }
    }


    private bool HasLineMoved()
    {
        if (curline == null)
            return false;

        // Check if the current position is different from the previous position
        bool hasMoved = curline.transform.position != previousPosition;

        // Update the previous position for the next frame
        previousPosition = curline.transform.position;
        Debug.LogError("line moved");
        return hasMoved;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SendLineMovementServerRpc(Vector3 newPosition)
    {
        BroadcastLineMovementClientRpc(newPosition);
    }

    [ObserversRpc]
    private void BroadcastLineMovementClientRpc(Vector3 newPosition)
    {
        if (!IsOwner)
        {
            // Update the position of the line renderer for all clients except the owner
            curline.transform.position = newPosition;
        }
    }

    private void DisableObjectManipulators()
    {
        foreach (var manipulator in FindObjectsOfType<ObjectManipulator>())
        {
            if (manipulator.gameObject != curline) // Avoid disabling manipulator on the current line
                manipulator.enabled = false;
        }
    }

    private void EnableObjectManipulators()
    {
        foreach (var manipulator in FindObjectsOfType<ObjectManipulator>())
        {
            manipulator.enabled = true;
        }
    }

    private Vector3 GetIndexTipPosition(ArticulatedHandController handController)
    {
        indexFinger = handController.transform.Find("NearInteractionModeDetector");
        playerScript.GetRayTarget();

        if (indexFinger != null)
        {
            return indexFinger.position;
        }
        return handController.transform.position;
    }

    private void CacheHandPoints()
    {
        GameObject leftHand = GameObject.Find("MRTK LeftHand Controller");
        if (leftHand != null)
        {
            leftHandClosePoint = leftHand.transform.Find("IndexTip PokeInteractor/PokeReticle/RingVisual");
        }

        GameObject rightHand = GameObject.Find("MRTK RightHand Controller");
        if (rightHand != null)
        {
            rightHandClosePoint = rightHand.transform.Find("IndexTip PokeInteractor/PokeReticle/RingVisual");
        }
    }

    private Vector3 GetHandPosition()
    {
        if (pinching.leftHandTriggerStatus && leftHandClosePoint != null)
        {
            return leftHandClosePoint.position;
        }
        else if (pinching.rightHandTriggerStatus && rightHandClosePoint != null)
        {
            return rightHandClosePoint.position;
        }
        return Vector3.zero;
    }

    #region Changing Color
    public void ChangeCurrentDrawingColor(string colorName) //call this is the color palette
    {

        Color newColor = colorChangingScript.GetColorFromString(colorName);
        RequestColorChangeServerRpc(newColor);
        isColorChosen = true;
    }

    private void ApplyCurrentDrawingColor(LineRenderer renderer, NetworkConnection playerConn)
    {
        if (IsLocalPlayer(playerConn))
        {
            if (lineColors.Count > 0)
            {
                renderer.material.color = lineColors[lineColors.Count - 1];
                previousColor = renderer.material.color;
            }
            else
            {
                renderer.material.color = previousColor;
            }
        }
        colorlineRenderers.Add(renderer); 
        renderer.material.color = previousColor;
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestColorChangeServerRpc(Color newColor)
    {
        BroadcastColorChangeClientRpc(newColor);
    }

    [ObserversRpc]
    private void BroadcastColorChangeClientRpc(Color newColor)
    {
        previousColor = newColor;
    }
    #endregion
}