using FishNet;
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

    private ObjectManipulator manipulationScript;
    private PinchTest pinching;
    [SyncVar]private GameObject curline;
    private Transform indexFinger;
    private LineRenderer lineRenderer; 
    private List<Vector3> pos = new List<Vector3>();
    private bool isColorChosen = false;
    private bool wasPinchingLastFrame = false;

    private List<LineRenderer> colorlineRenderers = new List<LineRenderer>();
    private List<Color> lineColors = new List<Color>();
    private Color previousColor;

    [SyncObject]
    private readonly SyncList<Vector3> syncLinePoints = new SyncList<Vector3>();

    // Start is called before the first frame update
    private void Start()
    {
        pinching = GetComponent<PinchTest>();
        SyncList<Vector3>.SyncListChanged onSyncLinePointsChanged = OnSyncLinePointsChanged;
        syncLinePoints.OnChange += onSyncLinePointsChanged;
    }

    private void OnSyncLinePointsChanged(SyncListOperation op, int index, Vector3 oldItem, Vector3 newItem, bool asServer)
    {
        if (op == SyncListOperation.Add)
        {
            //Handle the addition of newItem at index.
           UpdateLineRenderer();
        }
    }

    // Update is called once per frame
    private void Update()
    {

        Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);
        bool currentlyPinching = IsPinching();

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
        if (currentHandMode == handModes.interact)
        {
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

    private void UpdateLineRenderer()
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = syncLinePoints.Count;
            lineRenderer.SetPositions(syncLinePoints.ToArray());
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestDrawServerRpc(Vector3 position, bool isStarting, bool isEnding)
    {
        if (isStarting)
        {
            StartDrawClientRpc(position);
        }
        if (isEnding)
        {
            //Debug.LogError("Directly testing isEnding block"); // Confirm this executes
            if (curline != null)
            {
                //Debug.LogError("isEnding is true, inside condition.");
                UpdateDrawEndClientRpc(position); // Notify all clients to finalize drawing
                                                  //curline = null; // Set to null to indicate the end of drawing
            }
            else
            {
                Debug.LogError("curline is null at isEnding condition."); // Check if curline unexpectedly null
            }
        }
        else
        {
            // Update the drawing
            if (curline != null && lineRenderer != null)
            {
                // Inside the RequestDrawServerRpc or wherever UpdateDrawClientRpc is called
                //Log("Calling UpdateDrawClientRpc with position: " + position);
                UpdateDrawClientRpc(position);
            }
        }

    }

    [ObserversRpc]
    private void StartDrawClientRpc(Vector3 position)
    {
        // Initialize and start a new drawing
        curline = Instantiate(lineDrawPrefab);
        //curline.SetActive(true);

        

        lineRenderer = curline.GetComponent<LineRenderer>();


        Vector3 localPosition = curline.transform.InverseTransformPoint(position);

        // Set the initial position
        lineRenderer.positionCount = +1;
        lineRenderer.SetPosition(0, localPosition);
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
        //InstanceFinder.ServerManager.Spawn(curline);
        Debug.LogError($"curline after starting draw: {curline}");
    }

    [ObserversRpc]
    private void UpdateDrawClientRpc(Vector3 position)
    {
        curline.SetActive(true);
        // This check ensures the following logs and operations are executed on all clients, including host-client
        if (IsClient) // Includes host-client and pure clients
        {
            Debug.LogError("[Client/Host] Received drawing update. Position: " + position);

            if (curline != null && lineRenderer != null)
            {
                Vector3 localPosition = curline.transform.InverseTransformPoint(position);

                lineRenderer.positionCount += 1;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, localPosition);
            }
            else
            {
                Debug.LogError("[Client/Host] curline or lineRenderer is null when trying to update drawing.");
            }
        }
    }



    [ObserversRpc]
    private void UpdateDrawEndClientRpc(Vector3 position)
    {
        if (curline != null && lineRenderer != null)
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

    [ServerRpc(RequireOwnership = false)]
    private void Delete(Vector3 handPosition)
    {
        if (IsPinching())
        {
            RaycastHit hit;
            if (Physics.Raycast(handPosition, Vector3.forward, out hit))
            {
                LineRenderer hitLineRenderer = hit.collider.GetComponent<LineRenderer>();
                if (hitLineRenderer != null)
                {
                    RequestDeleteServerRpc(hit.collider.gameObject);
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


    [ServerRpc(RequireOwnership = false)]
    private void EnableManipulationServerRpc()
    {
        manipulationScript = curline.GetComponent<ObjectManipulator>();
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
    private void EnableOtherObjectManipulatorsClientRpc()
    {
        foreach (var otherObject in GameObject.FindObjectsOfType<ObjectManipulator>())
        {
            otherObject.enabled = true;
        }
    }


    private Vector3 GetIndexTipPosition(ArticulatedHandController handController)
    {
        indexFinger = handController.transform.Find("NearInteractionModeDetector");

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