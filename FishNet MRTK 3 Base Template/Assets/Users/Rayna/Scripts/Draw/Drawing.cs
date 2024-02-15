using FishNet.Connection;
using FishNet.Object;
using MixedReality.Toolkit.SpatialManipulation;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Drawing : NetworkBehaviour
{
    public handModes currentHandMode;
    public Material lineMaterial;
    public float lineWidth = 0.01f;

    [SerializeField] private GameObject lineDrawPrefab;
    [SerializeField] private ColorChangeDraw colorChangingScript;
    [SerializeField] private LayerMask deleteLayer;
    [SerializeField] private PlayerScript playerScript;
    [SerializeField] private GameObject currentLine;
    [SerializeField] public GameObject rayTarget;

    private PinchTracker pinching;
    private Transform leftHandClosePoint;
    private Transform rightHandClosePoint;
    private bool wasPinchingLastFrame = false;
    private Color currentColor;

    public enum handModes
    {
        interact,
        drawing,
        erasing
    }

    [System.Serializable]
    public struct DrawingData
    {
        public int DrawingId;
        public List<Vector3> Points;
        public Color Color;
        public float LineWidth;
    }

    private void Start()
    {
        pinching = GetComponent<PinchTracker>();
    }

    public override void OnStartClient()
    {
        if (!IsOwner)
        {
            GetComponent<Drawing>().enabled = false;
            return;
        }

        base.OnStartClient();
        playerScript = GetComponent<PlayerScript>();
        CacheHandPoints();
    }

    private void Update()
    {
        Vector3 handPosition = GetHandPosition();
        bool currentlyPinching = IsPinching();

        TypeOfState playerState = playerScript.currentState;
        switch (playerState)
        {
            case TypeOfState.Drawing:
                currentHandMode = handModes.drawing;
                DisableObjectManipulators();
                if (currentlyPinching && !wasPinchingLastFrame)
                {
                    StartLocalDrawing(handPosition);
                }
                else if (!currentlyPinching && wasPinchingLastFrame)
                {
                    CompleteDrawing();
                }
                else if (currentlyPinching)
                {
                    UpdateLocalDrawing(handPosition);
                }
                break;
            //case TypeOfState.Deleting:
            //    currentHandMode = handModes.erasing;
            //    if (currentlyPinching)
            //    {
            //        Delete();
            //    }               
            //    break;
            default:
                currentHandMode = handModes.interact;
                EnableObjectManipulators();
                playerScript.StealOwner();

                break;
        }
        wasPinchingLastFrame = currentlyPinching;
    }

    #region Hand Data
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

    private bool IsPinching()
    {
        return pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus);
    }
    #endregion

    private int GenerateDrawingId()
    {
        Guid guid = Guid.NewGuid();
        int hash = guid.GetHashCode();

        int newId = hash;
        return newId;
    }

    #region Local Drawing
    [SerializeField] private int currentDrawingId;
    private void StartLocalDrawing(Vector3 startPosition)
    {
        if (!IsOwner) return;
        currentDrawingId = GenerateDrawingId();

        DrawingData data = new DrawingData
        {
            DrawingId = currentDrawingId,
            Points = new List<Vector3> { startPosition },
            Color = currentColor,
            LineWidth = lineWidth
        };

        RequestSpawnDrawingServerRpc(data, base.Owner);
    }

    private void UpdateLocalDrawing(Vector3 currentPosition)
    {
        UpdateDrawingServerRpc(currentDrawingId, currentPosition);
    }

    private void CompleteDrawing()
    {
        CompleteDrawingServerRpc(currentDrawingId);
    }

    public void Delete()
    {
        DespawnObject(currentDrawingId);
    }
    #endregion

    #region Network Drawing
    public Dictionary<int, GameObject> drawingsById = new Dictionary<int, GameObject>();

    [ServerRpc(RequireOwnership = false)]
    private void RequestSpawnDrawingServerRpc(DrawingData data, NetworkConnection conn)
    {
        GameObject newDrawing = Instantiate(lineDrawPrefab);
        LineRenderer lr = newDrawing.GetComponent<LineRenderer>();
        if (lr != null)
        {
            lr.material = new Material(lineMaterial);
            lr.material.color = data.Color;
            lr.startWidth = lr.endWidth = data.LineWidth;
            lr.positionCount = 1;
            lr.SetPosition(0, data.Points[0]);
        }

        ServerManager.Spawn(newDrawing);
        drawingsById[data.DrawingId] = newDrawing;

        BroadcastStartDrawingObserversRpc(data.DrawingId, newDrawing);
    }
    [ObserversRpc(BufferLast = true)]
    private void BroadcastStartDrawingObserversRpc(int drawingID, GameObject go)
    {
        drawingsById[drawingID] = go;
    }

    [ServerRpc(RequireOwnership = false)]
    private void UpdateDrawingServerRpc(int drawingId, Vector3 newPosition)
    {
        if (drawingsById.TryGetValue(drawingId, out GameObject drawingObject))
        {
            LineRenderer lineRenderer = drawingObject.GetComponent<LineRenderer>();
            if (lineRenderer != null)
            {
                lineRenderer.positionCount += 1;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, newPosition);

                Vector3[] updatedPoints = new Vector3[lineRenderer.positionCount];
                for (int i = 0; i < lineRenderer.positionCount; i++)
                {
                    updatedPoints[i] = lineRenderer.GetPosition(i);
                }

                UpdateDrawingObserversRpc(drawingId, updatedPoints, lineRenderer.material.color, lineRenderer.startWidth);
            }
        }
    }

    [ObserversRpc(BufferLast = true)]
    private void UpdateDrawingObserversRpc(int drawingId, Vector3[] points, Color color, float lineWidth)
    {
        if (drawingsById.TryGetValue(drawingId, out GameObject drawingObject))
        {
            LineRenderer lr = drawingObject.GetComponent<LineRenderer>();
            if (lr != null)
            {
                lr.positionCount = points.Length;
                lr.SetPositions(points); 
                lr.material.color = color;
                lr.startWidth = lr.endWidth = lineWidth; 
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void CompleteDrawingServerRpc(int drawingId)
    {
        if (drawingsById.TryGetValue(drawingId, out GameObject drawingObject))
        {
            CompleteDrawingObserversRpc(drawingObject);
        }
    }

    [ObserversRpc(BufferLast = true)]
    private void CompleteDrawingObserversRpc(GameObject drawingObject)
    {
        LineRenderer lr = drawingObject.GetComponent<LineRenderer>();
        if (lr != null)
        {
            BoxCollider collider = drawingObject.GetComponent<BoxCollider>() ?? drawingObject.AddComponent<BoxCollider>();
            Bounds bounds = new Bounds(lr.GetPosition(0), Vector3.zero);
            for (int i = 0; i < lr.positionCount; i++)
            {
                bounds.Encapsulate(lr.GetPosition(i));
            }
            collider.center = bounds.center - drawingObject.transform.position;
            collider.size = bounds.size;

            // Activate the delete button
            Transform deleteButton = drawingObject.transform.Find("DeleteBtn");
            if (deleteButton != null) {
                deleteButton.gameObject.SetActive(true);

                // Position the delete button at the top right of the drawing
                Vector3 topRight = bounds.center + new Vector3(bounds.extents.x, bounds.extents.y, 0);
                deleteButton.position = drawingObject.transform.TransformPoint(topRight);
            }
        }
    }
    #endregion

    private void EnableObjectManipulators()
    {
        foreach (var manipulator in FindObjectsOfType<ObjectManipulator>())
        {
            manipulator.enabled = true;
        }
    }

    private void DisableObjectManipulators()
    {
        foreach (var manipulator in FindObjectsOfType<ObjectManipulator>())
        {
            if (manipulator.gameObject != currentLine || manipulator.gameObject == currentLine)
                manipulator.enabled = false;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void DespawnObject(int drawingId)
    {
        if (drawingsById.TryGetValue(drawingId, out GameObject drawingObject))
        {
            ServerManager.Despawn(drawingObject);
        }  
    }

    public void ChangeDrawingColor(string colorName)
    {
        Color newColor = colorChangingScript.GetColorFromString(colorName);
        currentColor = newColor;
    }
}