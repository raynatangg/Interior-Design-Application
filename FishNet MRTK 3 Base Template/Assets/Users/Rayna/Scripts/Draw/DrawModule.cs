using FishNet;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using MixedReality.Toolkit.Input;
using MixedReality.Toolkit.SpatialManipulation;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DrawModule : NetworkBehaviour
{
    public enum handModes
    {
        interact,
        drawing,
        erasing
    }

    [SyncVar] public handModes currentHandMode;
    public Material lineMaterial;
    public float lineWidth = 0.01f;

    [SerializeField] private GameObject lineDrawPrefab;
    [SerializeField] private ColorChanging colorChangingScript;

    private ObjectManipulator manipulationScript;
    private PinchTest pinching;
    private GameObject curline;
    private Transform indexFinger;
    private LineRenderer lineRenderer;
    private List<Vector3> pos = new List<Vector3>();
    private bool isColorChosen = false;
    private bool wasPinchingLastFrame = false;


    private List<LineRenderer> lineRenderers = new List<LineRenderer>();
    private List<Color> lineColors = new List<Color>();
    private Color previousColor;

    // Start is called before the first frame update
    private void Start()
    {
        pinching = GetComponent<PinchTest>();
    }

    // Update is called once per frame
    private void Update()
    {

        Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);
        bool currentlyPinching = IsPinching();

        // Example of handling drawing start and end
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
        else if (currentHandMode == handModes.erasing && currentlyPinching)
        {
            Delete(handPosition);
        }
        else if (currentHandMode == handModes.interact)
        {
            Interact();
        }
        wasPinchingLastFrame = currentlyPinching; // Track pinching status across frames
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestDrawServerRpc(Vector3 position, bool isStarting, bool isEnding)
    {
        if (IsPinching())
        {
            if (isStarting)
            {
                // Initialize and start a new drawing

                curline = Instantiate(lineDrawPrefab); // Replace with network-aware instantiation if needed
                InstanceFinder.ServerManager.Spawn(curline); // Spawn the object for all clients


                lineRenderer = curline.GetComponent<LineRenderer>();
                manipulationScript = curline.GetComponent<ObjectManipulator>();

                Vector3 localPosition = curline.transform.InverseTransformPoint(position);

                // Set the initial position
                lineRenderer.positionCount = 1;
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

                //lineRenderers.Add(lineRenderer); // Keep track of line renderers if needed
            }
            else if (isEnding)
            {
                if (curline != null)
                {
                    UpdateDrawEndClientRpc(position); // Notify all clients to finalize drawing
                    curline = null;
                }
            }
            else
            {
                // Update the drawing
                if (curline != null && lineRenderer != null)
                {
                    // Inside the RequestDrawServerRpc or wherever UpdateDrawClientRpc is called
                    Debug.Log("Calling UpdateDrawClientRpc with position: " + position);
                    UpdateDrawClientRpc(position);


                    //UpdateDrawClientRpc(position); // Notify all clients to update drawing
                }
            }
        }
    }

    [ObserversRpc]
    private void UpdateDrawClientRpc(Vector3 position)
    {
        if (curline != null && lineRenderer != null)
        {
            Vector3 localPosition = curline.transform.InverseTransformPoint(position);

            // Increment the positionCount first
            lineRenderer.positionCount += 1;

            // Set the position at the new last index, which is now positionCount - 1
            lineRenderer.SetPosition(lineRenderer.positionCount - 1, localPosition);
            Debug.LogError($"Client updating line position to: {position}");
        }
    }

    [ObserversRpc]
    private void UpdateDrawEndClientRpc(Vector3 position)
    {
        if (curline != null && lineRenderer != null)
        {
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
        // Enable manipulation on all relevant line objects
        EnableManipulationServerRpc();
    }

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
        foreach (LineRenderer lineRenderer in lineRenderers)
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