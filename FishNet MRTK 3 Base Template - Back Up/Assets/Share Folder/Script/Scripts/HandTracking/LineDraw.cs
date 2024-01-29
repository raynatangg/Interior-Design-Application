//using UnityEngine;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using Microsoft.MixedReality.Toolkit;
//using Microsoft.MixedReality.Toolkit.Input;
//public class LineDraw : MonoBehaviour
//{
//    public enum handModes
//    {
//        interact,
//        drawing,
//        erasing
//    }

//    public handModes currentHandMode;
//    public LineDraw theOtherHand;

//    public GameObject figer;
//    public Material currentLineMat;
//    public LineRenderer lineRenderer;
//    public List<Vector3> pos = new List<Vector3>();
//    public float lineWidth = 0.2f;

//    private HandGestureController handGestureController;
//    private GameObject curline;
//    private int positionCount = 0;
//    private bool isMousePressed = false;
//    private bool isPressing = false;
//    private int currentMode = 0;

//    [SerializeField]
//    private Material[] colors;

//    private void Start()
//    {
//        handGestureController = this.gameObject.GetComponent<HandGestureController>();
//    }
//    void Update()
//    {
//        if(currentHandMode == handModes.drawing)
//        {
//            if (handGestureController.isPinching)
//            {
//                if (!isPressing)
//                {
//                    isPressing = true;
//                    isMousePressed = true;
//                    positionCount = 0;
//                    curline = new GameObject();
//                    lineRenderer = curline.AddComponent<LineRenderer>();
//                    lineRenderer.material = currentLineMat;
//                    lineRenderer.startWidth = lineRenderer.endWidth = lineWidth;
//                    pos = new List<Vector3>();
//                    pos.Add(Vector3.zero);
//                }
//            }
//            if (!handGestureController.isPinching)
//            {
//                isMousePressed = false;
//                isPressing = false;

//                if (curline != null)
//                {
//                    BoxCollider boxCollider = curline.AddComponent<BoxCollider>();
//                    boxCollider.size = Vector3.zero;
//                    Bounds bounds = new Bounds(lineRenderer.GetPosition(0), Vector3.zero);
//                    for (int i = 0; i < lineRenderer.positionCount; i++)
//                    {
//                        bounds.Encapsulate(lineRenderer.GetPosition(i));
//                    }
//                    boxCollider.size = bounds.size;
//                    boxCollider.isTrigger = true;
//                    boxCollider.center = bounds.center;
//                    boxCollider.tag = "GameObject";
//                    curline = null;
//                }
//            }
//            if (isMousePressed)
//            {
//                if (handGestureController.pS > 0.8)
//                {
//                    lineRenderer.positionCount = positionCount + 1;
//                    lineRenderer.SetPosition(positionCount, figer.transform.position);
//                    pos.Add(figer.transform.position);
//                    positionCount++;
//                }
//            }
//        }
//    }
//    public void SwitchMode()
//    {
//        currentMode+= 1;
//        if (currentMode >= 3)
//        {
//            currentMode = 0;
//        }
//        switch (currentMode)
//        {
//            case 0:
//                currentHandMode = handModes.interact;
//                break;
//            case 1:
//                currentHandMode = handModes.drawing;
//                break;
//            case 2:
//                currentHandMode = handModes.erasing;
//                break;
//        }
//        theOtherHand.currentHandMode = currentHandMode;
//    }

//    public void SwitchColor(int number)
//    {
//        currentLineMat = colors[number];
//        theOtherHand.currentLineMat = colors[number];
//    }
//}