using FishNet;
using FishNet.Broadcast;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using MixedReality.Toolkit.Input;
using MixedReality.Toolkit.SpatialManipulation;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DrawTest : NetworkBehaviour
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

    [SyncObject]
    private readonly SyncList<Vector3> syncLinePoints = new SyncList<Vector3>();

    public struct DrawData : IBroadcast
    {
        public Vector3 position;
        public bool isStarting;
        public bool isEnding;
        public string colorName;
    }

    private void OnEnable()
    {
        InstanceFinder.ClientManager.RegisterBroadcast<DrawData>(OnDrawDataReceived);
    }
    private void OnDisable()
    {
        InstanceFinder.ClientManager.UnregisterBroadcast<DrawData>(OnDrawDataReceived);
    }

    private void Start()
    {
        pinching = GetComponent<PinchTracker>();
        if (pinching == null)
        {
            Debug.LogError("PinchTest component is not found on the GameObject.");
        }
    }


    private void Update()
    {
        Debug.LogError("Update called");
        // Existing logic to determine the state and position
        Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);
        Debug.LogError("Hand Position: " + handPosition);
        bool currentlyPinching = IsPinching();
        Debug.LogError("Currently Pinching: " + currentlyPinching);

        // Determine the current color name based on some logic or user input.
        // This should be updated based on your application's UI or any other mechanism to select colors.
        string currentColorName = ""; // Initialize with an empty string or fetch from a UI element or variable that holds the current color name

        // Handle different hand modes: drawing, erasing, and interacting
        switch (currentHandMode)
        {
            case handModes.drawing:
                Debug.LogError("Drawing mode active");
                // Check if started pinching, stopped pinching, or continuing pinching to draw
                SendDrawData(handPosition, currentlyPinching && !wasPinchingLastFrame, !currentlyPinching && wasPinchingLastFrame, currentColorName);
                break;
            case handModes.erasing:
                // Check if pinching to erase
                if (currentlyPinching)
                {
                    SendEraseData(handPosition); // Assuming SendEraseData is a method that you would implement similarly to SendDrawData for erasing
                }
                break;
            case handModes.interact:
                // Check if pinching to interact
                if (currentlyPinching)
                {
                    SendInteractData(handPosition); // Assuming SendInteractData is a method that you would implement for interaction
                }
                break;
        }

        wasPinchingLastFrame = currentlyPinching; // Track pinching status across frames
    }


    public void SendDrawData(Vector3 position, bool isStarting, bool isEnding, string colorName)
    {
        DrawData data = new DrawData()
        {
            position = position,
            isStarting = isStarting,
            isEnding = isEnding,
            colorName = colorName
        };

        if (InstanceFinder.IsServer)
            InstanceFinder.ServerManager.Broadcast(data);
        else if (InstanceFinder.IsClient)
            InstanceFinder.ClientManager.Broadcast(data);

        if (InstanceFinder.IsServer)
        {
            if (InstanceFinder.ServerManager == null)
            {
                Debug.LogError("ServerManager is null.");
                return;
            }
            // Server logic...
        }
        else if (InstanceFinder.IsClient)
        {
            if (InstanceFinder.ClientManager == null)
            {
                Debug.LogError("ClientManager is null.");
                return;
            }
            // Client logic...
        }

    }

    private void OnDrawDataReceived(DrawData data)
    {
        if (data.isStarting)
        {
            // Instantiate new line prefab and set it up
            curline = Instantiate(lineDrawPrefab);
            lineRenderer = curline.GetComponent<LineRenderer>();
            lineRenderer.material = new Material(lineMaterial);
            lineRenderer.startWidth = lineWidth;
            lineRenderer.endWidth = lineWidth;
            pos.Clear(); // Clearing the position list
            pos.Add(data.position); // Add the initial position
            lineRenderer.positionCount = pos.Count;
            lineRenderer.SetPositions(pos.ToArray());
        }
        else if (data.isEnding)
        {
            // Add the final point and update the line renderer
            pos.Add(data.position);
            lineRenderer.positionCount = pos.Count;
            lineRenderer.SetPositions(pos.ToArray());
        }
        else
        {
            // Continue drawing by adding new positions to the line
            pos.Add(data.position);
            lineRenderer.positionCount = pos.Count;
            lineRenderer.SetPositions(pos.ToArray());
        }

        // Handle color change if a color name is provided
        if (!string.IsNullOrEmpty(data.colorName))
        {
            Color newColor = colorChangingScript.GetColorFromString(data.colorName);
            if (lineRenderer != null)
            {
                lineRenderer.material.color = newColor;
            }
        }
    }

    public void SendEraseData(Vector3 handPosition)
    {
        EraseData data = new EraseData()
        {
            position = handPosition
            // Add other relevant data as needed, such as the ID of the object being erased, etc.
        };

        if (InstanceFinder.IsServer)
            InstanceFinder.ServerManager.Broadcast(data);
        else if (InstanceFinder.IsClient)
            InstanceFinder.ClientManager.Broadcast(data);
    }

    public struct EraseData : IBroadcast
    {
        public Vector3 position;
        // Add additional fields as necessary
    }

    public void SendInteractData(Vector3 handPosition)
    {
        InteractData data = new InteractData()
        {
            position = handPosition
            // Add other relevant data as needed, such as the ID of the object being interacted with, etc.
        };

        if (InstanceFinder.IsServer)
            InstanceFinder.ServerManager.Broadcast(data);
        else if (InstanceFinder.IsClient)
            InstanceFinder.ClientManager.Broadcast(data);
    }

    public struct InteractData : IBroadcast
    {
        public Vector3 position;
        // Add additional fields as necessary
    }

    private bool IsPinching()
    {
        // Check if the PinchTest component exists and if a pinch is detected
        return pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus);
    }

    private Vector3 GetIndexTipPosition(ArticulatedHandController handController)
    {
        if (handController == null)
        {
            Debug.LogError("HandController is null.");
            return Vector3.zero;
        }

        indexFinger = handController.transform.Find("NearInteractionModeDetector");

        if (indexFinger != null)
        {
            return indexFinger.position;
        }
        return handController.transform.position;
    }


}