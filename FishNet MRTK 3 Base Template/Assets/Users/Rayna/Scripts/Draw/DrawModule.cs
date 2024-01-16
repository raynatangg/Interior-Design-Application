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
    [SerializeField]private PlayerScript playerScript;

    private ObjectManipulator manipulationScript;
    private PinchTracker pinching;
    [SyncVar] private GameObject curline;
    private Transform indexFinger;
    private LineRenderer lineRenderer; 
    private List<Vector3> pos = new List<Vector3>();
    private bool isColorChosen = false;
    private bool wasPinchingLastFrame = false;

    private List<LineRenderer> colorlineRenderers = new List<LineRenderer>();
    private List<Color> lineColors = new List<Color>();
    private Color previousColor;
    private Vector3 previousPosition;

    [SyncObject]
    private readonly SyncList<Vector3> syncLinePoints = new SyncList<Vector3>();

    // Start is called before the first frame update
    private void Start()
    {
        pinching = GetComponent<PinchTracker>();
        playerScript = GetComponent<PlayerScript>();
        SyncList<Vector3>.SyncListChanged onSyncLinePointsChanged = OnSyncLinePointsChanged;
        syncLinePoints.OnChange += onSyncLinePointsChanged;
        if (curline != null)
            previousPosition = curline.transform.position;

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
        Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);
        bool currentlyPinching = IsPinching();

        if (IsClient && !IsOwner) 
        {
            TransferOwnershipToClient(InstanceFinder.ClientManager.Connection);
        }
        
        if (currentHandMode == handModes.drawing)
        {
            if (currentlyPinching && !wasPinchingLastFrame)
            {
                // Start drawing
                RequestDrawServerRpc(handPosition, true, false);
            }
            else if (!currentlyPinching && wasPinchingLastFrame)
            {
                // End drawing
                RequestDrawServerRpc(handPosition, false, true);
            }
            else if (currentlyPinching)
            {
                // Continue drawing
                RequestDrawServerRpc(handPosition, false, false);
            }

        }

        if (IsOwner)
        {
            if (currentHandMode == handModes.interact)
            {
                if (HasLineMoved())
                {
                    Vector3 newPosition = curline.transform.position;
                    // Send the new position to the server
                    SendLineMovementServerRpc(newPosition);
                }
                if (currentlyPinching)
                {

                    Interact();
                }
            }
            if (currentHandMode == handModes.erasing)
            {
                Delete(handPosition);
            }
            wasPinchingLastFrame = currentlyPinching; // Track pinching status across frames

        }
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
        DisableOtherObjectManipulators();
        if (isStarting)
        {
            StartDrawClientRpc(position, Owner);
        }
        else if (isEnding)
        {

            Debug.LogError($"In Requestserver for End Draw curline: " + curline == null);
            UpdateDrawEndClientRpc(position);

        }
        else 
        {

            Debug.LogError($"In Requestserver for Update Draw curline: " + curline == null);
            UpdateDrawClientRpc(position);

        }
    }

    private bool IsLocalPlayer(NetworkConnection playerConn)
    {
        return playerConn == InstanceFinder.ClientManager.Connection;
    }

    [ObserversRpc]
    private void StartDrawClientRpc(Vector3 position, NetworkConnection playerConn)
    {
        // Initialize and start a new drawing
        curline = Instantiate(lineDrawPrefab);
        InstanceFinder.ServerManager.Spawn(curline);

        lineRenderer = curline.GetComponent<LineRenderer>();
        manipulationScript = curline.GetComponent<ObjectManipulator>();
        manipulationScript.enabled = false;
        curline.SetActive(true);
        Vector3 localPosition = curline.transform.InverseTransformPoint(position);

        // Set the initial position
        lineRenderer.positionCount = +1;
        lineRenderer.SetPosition(0, localPosition);

        if (isColorChosen)
        {
            if (lineColors.Count > 0)
            {
                lineRenderer.material.color = lineColors[lineColors.Count - 1];
                previousColor = lineRenderer.material.color;
            }
            else
            {
                lineRenderer.material.color = previousColor;
            }
        }
        colorlineRenderers.Add(lineRenderer); // Keep track of line renderers if needed

        if (IsLocalPlayer(playerConn))
        {
            // Disable manipulator for the drawing player
            if (manipulationScript != null)
            {
                manipulationScript.enabled = false;
            }
        }
        else
        {
            // Enable manipulator for other players
            if (manipulationScript != null)
            {
                manipulationScript.enabled = true;
            }
        }
    }

    [ObserversRpc]
    private void UpdateDrawClientRpc(Vector3 position)
    {
        if (curline != null /*&& lineRenderer != null*/)
        {
            Vector3 localPosition = curline.transform.InverseTransformPoint(position);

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
        EnableManipulationServerRpc(); 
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

    [ObserversRpc]
    private void EnableManipulationServerRpc()
    {
        Debug.LogError(curline);
        foreach (LineRenderer lineRenderer in colorlineRenderers)
        {
            ObjectManipulator manipulationScript = lineRenderer.GetComponent<ObjectManipulator>();
            if (manipulationScript != null)
            {
                manipulationScript.enabled = true;
            }
        }

        // Notify all clients to enable other object manipulators
        EnableOtherObjectManipulatorsClientRpc();
    }

    [ObserversRpc]
    private void DisableOtherObjectManipulators()
    {
        foreach (var otherObject in GameObject.FindObjectsOfType<ObjectManipulator>())
        {
            if (otherObject.gameObject != curline)
            {
                otherObject.enabled = false;
            }
        }
    }

    [ObserversRpc]
    private void EnableOtherObjectManipulatorsClientRpc()
    {
        foreach (var otherObject in GameObject.FindObjectsOfType<ObjectManipulator>())
        {
            otherObject.enabled = true;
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


    [ServerRpc(RequireOwnership = false)]
    public void RequestChangeColorServerRpc(string colorName)
    {
        // Notify all clients about the color change
        UpdateColorClientRpc(colorName);
    }

    [ObserversRpc]
    public void UpdateColorClientRpc(string colorName)
    {
        // Perform the color change on each client
        Color newColor = colorChangingScript.GetColorFromString(colorName);
        lineColors.Add(newColor);
        previousColor = newColor;
        isColorChosen = true;

        // Update any UI or other elements that depend on the color here
        // For example, if you have a current drawing line or tool, update its color
    }
}