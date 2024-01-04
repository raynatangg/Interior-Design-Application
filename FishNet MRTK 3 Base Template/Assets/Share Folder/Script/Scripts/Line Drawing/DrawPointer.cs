//using Microsoft.MixedReality.Toolkit.Input;
////using Microsoft.MixedReality.Toolkit.Utilities;
//using MixedReality.Toolkit.Input;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class DrawPointer : MonoBehaviour
//{
//    [HideInInspector] public bool StartTracking = false;

//    [Header("Left Hand")]
//    [SerializeField] private GameObject leftPointerObject;
//    [SerializeField] private List<MeshRenderer> leftPointerMeshVisuals;

//    private ArticulatedHandController leftindexFingerPose;

//    [Header("Right Hand")]
//    [SerializeField] private GameObject rightPointerObject;
//    [SerializeField] private List<MeshRenderer> rightPointerMeshVisuals;

//    private ArticulatedHandController rightindexFingerPose;

//    private MaterialPropertyBlock mpb = null;
//    static readonly int colourProperty = Shader.PropertyToID("_Color");

//    public static DrawPointer Instance;

//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;
//        else
//            Destroy(gameObject);
//    }

//    private void Start()
//    {
//        ColourPaletteController.OnColourUpdated += UpdatePointerMeshVisuals;

//        EnableDrawPointer(StartTracking);
//    }

//    public void EnableDrawPointer(bool isEnabled)
//    {
//        PointerBehavior pointerBehavior = isEnabled ? PointerBehavior.AlwaysOff : PointerBehavior.Default;

//        // NOTE: Only setting far pointer + grab pointer + gaze pointer
//        PointerUtils.SetHandRayPointerBehavior(pointerBehavior, Handedness.Both);
//        PointerUtils.SetHandGrabPointerBehavior(pointerBehavior, Handedness.Both);
//        PointerUtils.SetGazePointerBehavior(pointerBehavior);

//        leftPointerObject.SetActive(isEnabled);
//        rightPointerObject.SetActive(isEnabled);

//        StartTracking = isEnabled;
//    }

//    private void UpdatePointerMeshVisuals(Color colour)
//    {
//        if (mpb == null)
//            mpb = new MaterialPropertyBlock();

//        mpb.SetColor(colourProperty, colour);

//        for (int i = 0; i < leftPointerMeshVisuals.Count; i++)
//        {
//            leftPointerMeshVisuals[i].SetPropertyBlock(mpb);
//        }

//        for (int i = 0; i < rightPointerMeshVisuals.Count; i++)
//        {
//            rightPointerMeshVisuals[i].SetPropertyBlock(mpb);
//        }
//    }

//    private void Update()
//    {
//        if (!StartTracking)
//            return;

//        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, Handedness.Left, out leftindexFingerPose))
//        {
//            leftPointerObject.transform.SetPositionAndRotation(leftindexFingerPose, leftindexFingerPose.rotationAction);
//            leftPointerObject.SetActive(true);
//        }
//        else
//        {
//            leftPointerObject.SetActive(false);
//        }

//        if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, Handedness.Right, out rightindexFingerPose))
//        {
//            rightPointerObject.transform.SetPositionAndRotation(rightindexFingerPose.Position, rightindexFingerPose.Rotation);
//            rightPointerObject.SetActive(true);
//        }
//        else
//        {
//            rightPointerObject.SetActive(false);
//        }
//    }
//}
