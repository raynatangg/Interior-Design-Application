using MixedReality.Toolkit.Input;
using MixedReality.Toolkit.SpatialManipulation;
using System.Collections.Generic;
using UnityEngine;

public class DrawingModule : MonoBehaviour
{
    public enum handModes
    {
        interact,
        drawing,
        erasing
    }

    //public handModes currentHandMode;
    public Material lineMaterial;
    public float lineWidth = 0.01f;

    [SerializeField] private GameObject lineDrawPrefab;
    [SerializeField] private ColorChanging colorChangingScript;

    private ObjectManipulator manipulationScript;
    [SerializeField] private PinchTracker pinching;
    private GameObject curline;
    private Transform indexFinger;
    private LineRenderer lineRenderer;
    private List<Vector3> pos = new List<Vector3>();
    private int positionCount = 0;
    private bool isPressing;
    private bool isColorChosen = false;

    private List<LineRenderer> lineRenderers = new List<LineRenderer>();
    private List<Color> lineColors = new List<Color>();
    private Color previousColor;

    [SerializeField] PlayerScript player;

    private void Start()
    {
        //pinching = GetComponent<PinchTest>();
        if (pinching == null)
        {
            Debug.LogError("PinchTest script not found on this GameObject.");
        }

        if (colorChangingScript == null)
        {
            Debug.LogError("ColorChanging script not found.");
        }
        
    }

    private void Update()
    {
        Drawing();
        Interact();
        Delete();
    }

    private void Drawing()
    {
        if (player.currentState == TypeOfState.Drawing)
        {
            DisableOtherObjectManipulators();
            if (pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus))
            {
                if (isColorChosen)
                {
                    if (!isPressing)
                    {
                        isPressing = true;
                        positionCount = 0;

                        curline = Instantiate(lineDrawPrefab);
                        lineRenderer = curline.GetComponent<LineRenderer>();
                        manipulationScript = curline.GetComponent<ObjectManipulator>();

                        if (lineRenderer != null)
                        {
                            lineRenderer.material = new Material(lineMaterial);
                            lineRenderer.startWidth = lineRenderer.endWidth = lineWidth;
                            pos = new List<Vector3>();
                            pos.Add(Vector3.zero);

                            if (lineColors.Count > 0)
                            {
                                lineRenderer.material.color = lineColors[lineColors.Count - 1];
                                previousColor = lineRenderer.material.color;
                            }
                            else
                            {
                                lineRenderer.material.color = previousColor;
                            }
                            lineRenderers.Add(lineRenderer);
                        }
                    }
                    CaptureHandPositionAndUpdateLineRenderer();
                }
            }
            else if (isPressing)
            {
                isPressing = false;

                if (curline != null)
                {
                    if (manipulationScript != null)
                    {
                        manipulationScript.enabled = false;
                    }
                    BoxCollider boxCollider = curline.GetComponent<BoxCollider>();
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
    }

    private void Interact()
    {
        if (player.currentState == TypeOfState.Default)
        {
            foreach (LineRenderer lineRenderer in lineRenderers)
            {
                if(lineRenderer != null) {
                    ObjectManipulator manipulationScript = lineRenderer.GetComponent<ObjectManipulator>();
                    if (manipulationScript != null) {
                        manipulationScript.enabled = true;
                    }
                }
            }
            EnableOtherObjectManipulators();
        }
    }

    private void Delete()
    {
        if (player.currentState == TypeOfState.Deleting)
        {
            if (manipulationScript != null)
            {
                manipulationScript.enabled = true;
            }

            if (pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus))
            {
                Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);

                RaycastHit hit;
                if (Physics.Raycast(handPosition, Vector3.forward, out hit))
                {
                    LineRenderer hitLineRenderer = hit.collider.GetComponent<LineRenderer>();
                    if (hitLineRenderer != null)
                    {
                        Destroy(hitLineRenderer.gameObject);
                    }
                }
            }
        }
    }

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

    private void EnableOtherObjectManipulators()
    {
        foreach (var otherObject in GameObject.FindObjectsOfType<ObjectManipulator>())
        {
            otherObject.enabled = true;
        }
    }

    private void CaptureHandPositionAndUpdateLineRenderer()
    {
        Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);
        Vector3 localHandPosition = curline.transform.InverseTransformPoint(handPosition);
        lineRenderer.positionCount = positionCount + 1;
        lineRenderer.SetPosition(positionCount, localHandPosition);
        pos.Add(localHandPosition);
        positionCount++;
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

    public void ChangeColor(string colorName)
    {

        Color newColor = colorChangingScript.GetColorFromString(colorName);
        lineColors.Add(newColor);
        previousColor = newColor;
        isColorChosen = true;        
    }
}
