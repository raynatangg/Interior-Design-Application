using MixedReality.Toolkit;
using MixedReality.Toolkit.Input;
using MixedReality.Toolkit.SpatialManipulation;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DrawingModule : MonoBehaviour
{
    public enum handModes
    {
        interact,
        drawing,
        erasing
    }

    public handModes currentHandMode;
    public Material currentLineMat;
    public LineRenderer lineRenderer;
    public List<Vector3> pos = new List<Vector3>();
    public float lineWidth = 0.01f;
    public Transform indexFinger;

    [SerializeField] GameObject lineDraw;
    [SerializeField] private Material[] colors;

    private PinchTest pinching;
    private GameObject curline;
    private int positionCount = 0;
    private bool isMousePressed;
    private bool isPressing;
    private int currentMode = 0;
    private int currentColorIndex = 0;



    private void Start()
    {
        pinching = GetComponent<PinchTest>();
        if (pinching == null)
        {
            Debug.LogError("PinchTest script not found on this GameObject.");
        }
    }

    private void Update()
    {
        Drawing();
    }


    private void Drawing()
    {
        if (currentHandMode == handModes.drawing)
        {
            if (pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus))
            {
                if (!isPressing)
                {

                    isPressing = true;
                    isMousePressed = true;
                    positionCount = 0;
                    curline = Instantiate(lineDraw);
                    lineRenderer = curline.GetComponentInChildren<LineRenderer>();
                    lineRenderer.material = currentLineMat;
                    SwitchColor(currentColorIndex);
                    lineRenderer.startWidth = lineRenderer.endWidth = lineWidth;
                    pos = new List<Vector3>();
                    pos.Add(Vector3.zero);

                }

                if (isMousePressed)
                {
                    Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);

                    Vector3 localHandPosition = curline.transform.InverseTransformPoint(handPosition);


                    lineRenderer.positionCount = positionCount + 1;
                    lineRenderer.SetPosition(positionCount, localHandPosition);
                    pos.Add(localHandPosition);
                    positionCount++;
                }
            }
            else if (isPressing)
            {
                Debug.LogError("Stop Drawing");
                isMousePressed = false;
                isPressing = false;

                if (curline != null)
                {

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
        if (currentHandMode == handModes.interact)
        {

        }
    }

    #region Switiching Mode
    public void SwitchMode()
    {
        currentMode += 1;
        if (currentMode >= 3)
        {
            currentMode = 0;
        }
        switch (currentMode)
        {
            case 0:
                currentHandMode = handModes.interact;
                break;
            case 1:
                currentHandMode = handModes.drawing;
                break;
            case 2:
                currentHandMode = handModes.erasing;
                break;
        }
    }
    #endregion

    #region Getting Tip Position
    private Vector3 GetIndexTipPosition(ArticulatedHandController handController)
    {
        indexFinger = handController.transform.Find("NearInteractionModeDetector");

        if (indexFinger != null)
        {
            return indexFinger.position;
        }
        else
        {
            Debug.LogWarning("index not found!");
        }

        // Fallback to hand position if the hierarchy is not as expected
        return handController.transform.position;
    }
    #endregion

    public void SwitchColor(int number)
    {
        currentLineMat = colors[number];
        //theOtherHand.currentLineMat = colors[number];
        currentColorIndex = number;
    }
}
