//using System.Collections.Generic;
//using UnityEngine;
////using MixedReality.Toolkit.Utilities;
////using Microsoft.MixedReality.Toolkit.Input;
//using MixedReality.Toolkit;
//using MixedReality.Toolkit.Input;

////using MixedReality.Toolkit.dll;
//public class PlayerHandMechanics : MonoBehaviour
//{
//    /// <summary>
//    /// This script allows us to see other networked player hands!
//    /// Especially useful in remote apps
//    /// Disclaimer: It might eat up resources as we are sending data of the user's joints across the session network
//    /// </summary>

//    //public PhotonPlayer myPhotonPlayer;
//    public PlayerCam myFishNetPlayer;
//    bool isMine;



//    MixedRealityPose pose;

//    #region Default Joint Pose Variables
//    public bool ShowHandBySideWhenDisabled;

//    [Header("Default Left Hand Joint Pose")]
//    [SerializeField] private Vector3 default_leftWristPos;
//    [SerializeField] private Quaternion default_leftWristRot;
//    [SerializeField] private Quaternion default_leftThumbProximalJointRot;
//    [SerializeField] private Quaternion default_leftThumbDistalJointRot;
//    [SerializeField] private Quaternion default_leftThumbTipRot;
//    [SerializeField] private Quaternion default_leftIndexKnuckleRot;
//    [SerializeField] private Quaternion default_leftIndexMiddleJointRot;
//    [SerializeField] private Quaternion default_leftIndexDistalJointRot;
//    [SerializeField] private Quaternion default_leftIndexTipRot;
//    [SerializeField] private Quaternion default_leftMiddleKnuckleRot;
//    [SerializeField] private Quaternion default_leftMiddleMiddleJointRot;
//    [SerializeField] private Quaternion default_leftMiddleDistalJointRot;
//    [SerializeField] private Quaternion default_leftMiddleTipRot;
//    [SerializeField] private Quaternion default_leftRingKnuckleRot;
//    [SerializeField] private Quaternion default_leftRingMiddleJointRot;
//    [SerializeField] private Quaternion default_leftRingDistalJointRot;
//    [SerializeField] private Quaternion default_leftRingTipRot;
//    [SerializeField] private Quaternion default_leftPinkyKnuckleRot;
//    [SerializeField] private Quaternion default_leftPinkyMiddleJointRot;
//    [SerializeField] private Quaternion default_leftPinkyDistalJointRot;
//    [SerializeField] private Quaternion default_leftPinkyTipRot;

//    [Header("Default Right Hand Joint Pose")]
//    [SerializeField] private Vector3 default_rightWristPos;
//    [SerializeField] private Quaternion default_rightWristRot;
//    [SerializeField] private Quaternion default_rightThumbProximalJointRot;
//    [SerializeField] private Quaternion default_rightThumbDistalJointRot;
//    [SerializeField] private Quaternion default_rightThumbTipRot;
//    [SerializeField] private Quaternion default_rightIndexKnuckleRot;
//    [SerializeField] private Quaternion default_rightIndexMiddleJointRot;
//    [SerializeField] private Quaternion default_rightIndexDistalJointRot;
//    [SerializeField] private Quaternion default_rightIndexTipRot;
//    [SerializeField] private Quaternion default_rightMiddleKnuckleRot;
//    [SerializeField] private Quaternion default_rightMiddleMiddleJointRot;
//    [SerializeField] private Quaternion default_rightMiddleDistalJointRot;
//    [SerializeField] private Quaternion default_rightMiddleTipRot;
//    [SerializeField] private Quaternion default_rightRingKnuckleRot;
//    [SerializeField] private Quaternion default_rightRingMiddleJointRot;
//    [SerializeField] private Quaternion default_rightRingDistalJointRot;
//    [SerializeField] private Quaternion default_rightRingTipRot;
//    [SerializeField] private Quaternion default_rightPinkyKnuckleRot;
//    [SerializeField] private Quaternion default_rightPinkyMiddleJointRot;
//    [SerializeField] private Quaternion default_rightPinkyDistalJointRot;
//    [SerializeField] private Quaternion default_rightPinkyTipRot;
//    #endregion

//    #region Joint Declarations
//    [Header("Left Hand")]
//    [SerializeField] SkinnedMeshRenderer[] leftSkinnedMeshRenderers;
//    public Transform left_Wrist;
//    public Transform left_ThumbProximalJoint;
//    public Transform left_ThumbDistalJoint;
//    public Transform left_ThumbTip;
//    public Transform left_IndexKnuckle;
//    public Transform left_IndexMiddleJoint;
//    public Transform left_IndexDistalJoint;
//    public Transform left_IndexTip;
//    public Transform left_MiddleKnuckle;
//    public Transform left_MiddleMiddleJoint;
//    public Transform left_MiddleDistalJoint;
//    public Transform left_MiddleTip;
//    public Transform left_RingKnuckle;
//    public Transform left_RingMiddleJoint;
//    public Transform left_RingDistalJoint;
//    public Transform left_RingTip;
//    public Transform left_PinkyKnuckle;
//    public Transform left_PinkyMiddleJoint;
//    public Transform left_PinkyDistalJoint;
//    public Transform left_PinkyTip;
//    public Vector3 left_ModelFingerPointing = new Vector3(0, 0, 0);
//    public Vector3 left_ModelPalmFacing = new Vector3(0, 0, 0);
//    [SerializeField] bool left_isEnabled;

//    [Header("Right Hand")]
//    [SerializeField] SkinnedMeshRenderer[] rightSkinnedMeshRenderers;
//    public Transform right_Wrist;
//    public Transform right_ThumbProximalJoint;
//    public Transform right_ThumbDistalJoint;
//    public Transform right_ThumbTip;
//    public Transform right_IndexKnuckle;
//    public Transform right_IndexMiddleJoint;
//    public Transform right_IndexDistalJoint;
//    public Transform right_IndexTip;
//    public Transform right_MiddleKnuckle;
//    public Transform right_MiddleMiddleJoint;
//    public Transform right_MiddleDistalJoint;
//    public Transform right_MiddleTip;
//    public Transform right_RingKnuckle;
//    public Transform right_RingMiddleJoint;
//    public Transform right_RingDistalJoint;
//    public Transform right_RingTip;
//    public Transform right_PinkyKnuckle;
//    public Transform right_PinkyMiddleJoint;
//    public Transform right_PinkyDistalJoint;
//    public Transform right_PinkyTip;
//    public Vector3 right_ModelFingerPointing = new Vector3(0, 0, 0);
//    public Vector3 right_ModelPalmFacing = new Vector3(0, 0, 0);
//    [SerializeField] bool right_isEnabled;
//    #endregion

//    public void Initialise()
//    {
//        //Disable this user's Hand Renderer if this PlayerHandMechanics gameobject belongs to device's user so that the user don't need to see their own hands
//        isMine = myFishNetPlayer.IsOwner; //this.GetComponent<Photon.Pun.PhotonView>().IsMine;

//        if (isMine)
//        {
//#if !UNITY_EDITOR
//            for (int i = 0; i < leftSkinnedMeshRenderers.Length; i++)
//            {
//                leftSkinnedMeshRenderers[i].enabled = false;
//            }
//            for (int j = 0; j < rightSkinnedMeshRenderers.Length; j++)
//            {
//                rightSkinnedMeshRenderers[j].enabled = false;
//            }
//#endif
//            if (ShowHandBySideWhenDisabled)
//            {
//                InitialiseDefaultHandPositions();
//                BeforeSendNetworkCommand("Left", true);
//                BeforeSendNetworkCommand("Right", true);
//            }
//        }
//    }

//    private void InitialiseDefaultHandPositions()
//    {
//        left_Wrist.localPosition = default_leftWristPos;
//        left_Wrist.localRotation = default_leftWristRot;
//        left_ThumbProximalJoint.localRotation = default_leftThumbProximalJointRot;
//        left_ThumbDistalJoint.localRotation = default_leftThumbDistalJointRot;
//        left_ThumbTip.localRotation = default_leftThumbTipRot;
//        left_IndexKnuckle.localRotation = default_leftIndexKnuckleRot;
//        left_IndexMiddleJoint.localRotation = default_leftIndexMiddleJointRot;
//        left_IndexDistalJoint.localRotation = default_leftIndexDistalJointRot;
//        left_IndexTip.localRotation = default_leftIndexTipRot;
//        left_MiddleKnuckle.localRotation = default_leftMiddleKnuckleRot;
//        left_MiddleMiddleJoint.localRotation = default_leftMiddleMiddleJointRot;
//        left_MiddleDistalJoint.localRotation = default_leftMiddleDistalJointRot;
//        left_MiddleTip.localRotation = default_leftMiddleTipRot;
//        left_RingKnuckle.localRotation = default_leftRingKnuckleRot;
//        left_RingMiddleJoint.localRotation = default_leftRingMiddleJointRot;
//        left_RingDistalJoint.localRotation = default_leftRingDistalJointRot;
//        left_RingTip.localRotation = default_leftRingTipRot;
//        left_PinkyKnuckle.localRotation = default_leftPinkyKnuckleRot;
//        left_PinkyMiddleJoint.localRotation = default_leftPinkyMiddleJointRot;
//        left_PinkyDistalJoint.localRotation = default_leftPinkyDistalJointRot;
//        left_PinkyTip.localRotation = default_leftPinkyTipRot;

//        right_Wrist.localPosition = default_rightWristPos;
//        right_Wrist.localRotation = default_rightWristRot;
//        right_ThumbProximalJoint.localRotation = default_rightThumbProximalJointRot;
//        right_ThumbDistalJoint.localRotation = default_rightThumbDistalJointRot;
//        right_ThumbTip.localRotation = default_rightThumbTipRot;
//        right_IndexKnuckle.localRotation = default_rightIndexKnuckleRot;
//        right_IndexMiddleJoint.localRotation = default_rightIndexMiddleJointRot;
//        right_IndexDistalJoint.localRotation = default_rightIndexDistalJointRot;
//        right_IndexTip.localRotation = default_rightIndexTipRot;
//        right_MiddleKnuckle.localRotation = default_rightMiddleKnuckleRot;
//        right_MiddleMiddleJoint.localRotation = default_rightMiddleMiddleJointRot;
//        right_MiddleDistalJoint.localRotation = default_rightMiddleDistalJointRot;
//        right_MiddleTip.localRotation = default_rightMiddleTipRot;
//        right_RingKnuckle.localRotation = default_rightRingKnuckleRot;
//        right_RingMiddleJoint.localRotation = default_rightRingMiddleJointRot;
//        right_RingDistalJoint.localRotation = default_rightRingDistalJointRot;
//        right_RingTip.localRotation = default_rightRingTipRot;
//        right_PinkyKnuckle.localRotation = default_rightPinkyKnuckleRot;
//        right_PinkyMiddleJoint.localRotation = default_rightPinkyMiddleJointRot;
//        right_PinkyDistalJoint.localRotation = default_rightPinkyDistalJointRot;
//        right_PinkyTip.localRotation = default_rightPinkyTipRot;
//    }

//    private void BeforeSendNetworkCommand(string _hand, bool _isEnabled)
//    {
//        if (ShowHandBySideWhenDisabled)
//        {
//            switch (_hand)
//            {
//                case "Left":
//                    if (!left_isEnabled && _isEnabled)
//                    {
//                       OnHandUpdate?.Invoke(_hand, true);
//                        left_isEnabled = _isEnabled;
//                        //myPhotonPlayer.leftHand.SetActive(_isEnabled);
//                        myFishNetPlayer.leftHand.SetActive(_isEnabled);
//                    }
//                    break;

//                case "Right":
//                    if (!right_isEnabled && _isEnabled)
//                    {
//                        OnHandUpdate?.Invoke(_hand, true);


//                        right_isEnabled = _isEnabled;
//                        //myPhotonPlayer.rightHand.SetActive(_isEnabled);
//                        myFishNetPlayer.rightHand.SetActive(_isEnabled);
//                    }
//                    break;
//            }
//            return;
//        }
//        ///<Summary>
//        ///This function prevents sending updating of Hands to other clients every frame
//        ///</Summary>
//        switch (_hand)
//        {
//            case "Left":
//                if (left_isEnabled != _isEnabled)
//                {
//                    if (_isEnabled)
//                        OnHandUpdate?.Invoke(_hand, true);
//                    else
//                        OnHandUpdate?.Invoke(_hand, false);

//                    left_isEnabled = _isEnabled;
//                    //myPhotonPlayer.leftHand.SetActive(_isEnabled);
//                    myFishNetPlayer.leftHand.SetActive(_isEnabled);
//                }
//                break;

//            case "Right":
//                if (right_isEnabled != _isEnabled)
//                {
//                    if (_isEnabled)
//                        OnHandUpdate?.Invoke(_hand, true);
//                    else
//                        OnHandUpdate?.Invoke(_hand, false);

//                    right_isEnabled = _isEnabled;
//                    //myPhotonPlayer.rightHand.SetActive(_isEnabled);
//                    myFishNetPlayer.rightHand.SetActive(_isEnabled);
//                }
//                break;
//        }
//    }

//    private void Update()
//    {
//        if (isMine)
//        {
//#region Left Hand
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Wrist, Handedness.Left, out pose))
//            {
//                BeforeSendNetworkCommand("Left", true);
//                left_Wrist.position = pose.Position;
//            }
//            else
//            {
//                BeforeSendNetworkCommand("Left", false);
//                if (ShowHandBySideWhenDisabled)
//                    left_Wrist.localPosition = default_leftWristPos;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Palm, Handedness.Left, out pose))
//                left_Wrist.rotation = pose.Rotation * userBoneRotation_Left;
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_Wrist.localRotation = default_leftWristRot;
//            }

//#region Thumb
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbProximalJoint, Handedness.Left, out pose))
//                left_ThumbProximalJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_ThumbProximalJoint.localRotation = default_leftThumbProximalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbDistalJoint, Handedness.Left, out pose))
//                left_ThumbDistalJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_ThumbDistalJoint.localRotation = default_leftThumbDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbTip, Handedness.Left, out pose))
//                left_ThumbTip.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_ThumbTip.localRotation = default_leftThumbTipRot;
//            }
//#endregion

//#region Index
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexKnuckle, Handedness.Left, out pose))
//                left_IndexKnuckle.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_IndexKnuckle.localRotation = default_leftIndexKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexMiddleJoint, Handedness.Left, out pose))
//                left_IndexMiddleJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_IndexMiddleJoint.localRotation = default_leftIndexMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexDistalJoint, Handedness.Left, out pose))
//                left_IndexDistalJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_IndexDistalJoint.localRotation = default_leftIndexDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, Handedness.Left, out pose))
//                left_IndexTip.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_IndexTip.localRotation = default_leftIndexTipRot;
//            }
//#endregion

//#region Middle
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleKnuckle, Handedness.Left, out pose))
//                left_MiddleKnuckle.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_MiddleKnuckle.localRotation = default_leftMiddleKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleMiddleJoint, Handedness.Left, out pose))
//                left_MiddleMiddleJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_MiddleMiddleJoint.localRotation = default_leftMiddleMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleDistalJoint, Handedness.Left, out pose))
//                left_MiddleDistalJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_MiddleDistalJoint.localRotation = default_leftMiddleDistalJointRot;
//            }


//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleTip, Handedness.Left, out pose))
//                left_MiddleTip.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_MiddleTip.localRotation = default_leftMiddleTipRot;
//            }

//#endregion

//#region Ring
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingKnuckle, Handedness.Left, out pose))
//                left_RingKnuckle.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_RingKnuckle.localRotation = default_leftRingKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingMiddleJoint, Handedness.Left, out pose))
//                left_RingMiddleJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_RingMiddleJoint.localRotation = default_leftRingMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingDistalJoint, Handedness.Left, out pose))
//                left_RingDistalJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_RingDistalJoint.localRotation = default_leftRingDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingTip, Handedness.Left, out pose))
//                left_RingTip.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_RingTip.localRotation = default_leftRingTipRot;
//            }
//#endregion

//#region Pinky
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyKnuckle, Handedness.Left, out pose))
//                left_PinkyKnuckle.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_PinkyKnuckle.localRotation = default_leftPinkyKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyMiddleJoint, Handedness.Left, out pose))
//                left_PinkyMiddleJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_PinkyMiddleJoint.localRotation = default_leftPinkyMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyDistalJoint, Handedness.Left, out pose))
//                left_PinkyDistalJoint.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_PinkyDistalJoint.localRotation = default_leftPinkyDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyTip, Handedness.Left, out pose))
//                left_PinkyTip.rotation = pose.Rotation * Reorientation_Left();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    left_PinkyTip.localRotation = default_leftPinkyTipRot;
//            }
//#endregion

//#endregion

//#region Right Hand
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Wrist, Handedness.Right, out pose))
//            {
//                BeforeSendNetworkCommand("Right", true);
//                right_Wrist.position = pose.Position;
//            }
//            else
//            {
//                BeforeSendNetworkCommand("Right", false);
//                if (ShowHandBySideWhenDisabled)
//                    right_Wrist.localPosition = default_rightWristPos;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.Palm, Handedness.Right, out pose))
//                right_Wrist.rotation = pose.Rotation * userBoneRotation_Right;
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_Wrist.localRotation = default_rightWristRot;
//            }

//#region Thumb
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbProximalJoint, Handedness.Right, out pose))
//                right_ThumbProximalJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_ThumbProximalJoint.localRotation = default_rightThumbProximalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbDistalJoint, Handedness.Right, out pose))
//                right_ThumbDistalJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_ThumbDistalJoint.localRotation = default_rightThumbDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.ThumbTip, Handedness.Right, out pose))
//                right_ThumbTip.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_ThumbTip.localRotation = default_rightThumbTipRot;
//            }
//#endregion

//#region Index
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexKnuckle, Handedness.Right, out pose))
//                right_IndexKnuckle.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_IndexKnuckle.localRotation = default_rightIndexKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexMiddleJoint, Handedness.Right, out pose))
//                right_IndexMiddleJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_IndexMiddleJoint.localRotation = default_rightIndexMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexDistalJoint, Handedness.Right, out pose))
//                right_IndexDistalJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_IndexDistalJoint.localRotation = default_rightIndexDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.IndexTip, Handedness.Right, out pose))
//                right_IndexTip.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_IndexTip.localRotation = default_rightIndexTipRot;
//            }
//#endregion

//#region Middle
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleKnuckle, Handedness.Right, out pose))
//                right_MiddleKnuckle.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_MiddleKnuckle.localRotation = default_rightMiddleKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleMiddleJoint, Handedness.Right, out pose))
//                right_MiddleMiddleJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_MiddleMiddleJoint.localRotation = default_rightMiddleMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleDistalJoint, Handedness.Right, out pose))
//                right_MiddleDistalJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_MiddleDistalJoint.localRotation = default_rightMiddleDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.MiddleTip, Handedness.Right, out pose))
//                right_MiddleTip.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_MiddleTip.localRotation = default_rightMiddleTipRot;
//            }
//#endregion

//#region Ring
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingKnuckle, Handedness.Right, out pose))
//                right_RingKnuckle.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_RingKnuckle.localRotation = default_rightRingKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingMiddleJoint, Handedness.Right, out pose))
//                right_RingMiddleJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_RingMiddleJoint.localRotation = default_rightRingMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingDistalJoint, Handedness.Right, out pose))
//                right_RingDistalJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_RingDistalJoint.localRotation = default_rightRingDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.RingTip, Handedness.Right, out pose))
//                right_RingTip.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_RingTip.localRotation = default_rightRingTipRot;
//            }
//#endregion

//#region Pinky
//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyKnuckle, Handedness.Right, out pose))
//                right_PinkyKnuckle.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_PinkyKnuckle.localRotation = default_rightPinkyKnuckleRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyMiddleJoint, Handedness.Right, out pose))
//                right_PinkyMiddleJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_PinkyMiddleJoint.localRotation = default_rightPinkyMiddleJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyDistalJoint, Handedness.Right, out pose))
//                right_PinkyDistalJoint.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_PinkyDistalJoint.localRotation = default_rightPinkyDistalJointRot;
//            }

//            if (HandJointUtils.TryGetJointPose(TrackedHandJoint.PinkyTip, Handedness.Right, out pose))
//                right_PinkyTip.rotation = pose.Rotation * Reorientation_Right();
//            else
//            {
//                if (ShowHandBySideWhenDisabled)
//                    right_PinkyTip.localRotation = default_rightPinkyTipRot;
//            }
//#endregion

//#endregion
//        }
//    }

//    private Quaternion userBoneRotation_Left
//    {
//        get
//        {
//            if (left_ModelFingerPointing == Vector3.zero || left_ModelPalmFacing == Vector3.zero)
//            {
//                return Quaternion.identity;
//            }
//            return Quaternion.Inverse(Quaternion.LookRotation(left_ModelFingerPointing, -left_ModelPalmFacing));
//        }
//    }

//    private Quaternion userBoneRotation_Right
//    {
//        get
//        {
//            if (right_ModelFingerPointing == Vector3.zero || right_ModelPalmFacing == Vector3.zero)
//            {
//                return Quaternion.identity;
//            }
//            return Quaternion.Inverse(Quaternion.LookRotation(right_ModelFingerPointing, -right_ModelPalmFacing));
//        }
//    }

//    private Quaternion Reorientation_Left()
//    {
//        return Quaternion.Inverse(Quaternion.LookRotation(left_ModelFingerPointing, -left_ModelPalmFacing));
//    }

//    private Quaternion Reorientation_Right()
//    {
//        return Quaternion.Inverse(Quaternion.LookRotation(right_ModelFingerPointing, -right_ModelPalmFacing));
//    }

//#region Photon Methods
//    public delegate void PlayerHandMechanicsDelegate(string _hand, bool _isEnabled);

//    public void UpdatePlayerHandState(string _hand, bool _isEnabled, bool _isHost)
//    {
//        switch (_hand)
//        {
//            case "Right":
//                if (_isHost)
//                {
//                    for (int i = 0; i < rightSkinnedMeshRenderers.Length; i++)
//                    {
//                        rightSkinnedMeshRenderers[i].enabled = false;
//                    }
//                }
//                else
//                {
//                    if (ShowHandBySideWhenDisabled)
//                        myFishNetPlayer.rightHand.SetActive(true);
//                    else
//                        myFishNetPlayer.rightHand.SetActive(_isEnabled);
//                }

//                break;

//            case "Left":
//                if (_isHost)
//                {
//                    for (int i = 0; i < leftSkinnedMeshRenderers.Length; i++)
//                    {
//                        leftSkinnedMeshRenderers[i].enabled = false;
//                    }
//                }
//                else
//                {
//                    if (ShowHandBySideWhenDisabled)
//                        myFishNetPlayer.leftHand.SetActive(true);
//                    else
//                        myFishNetPlayer.leftHand.SetActive(_isEnabled);
//                }

//                break;
//        }
//    }

//    public event PlayerHandMechanicsDelegate OnHandUpdate;
//#endregion
//}

