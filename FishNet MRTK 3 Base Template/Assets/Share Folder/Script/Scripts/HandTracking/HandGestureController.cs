//using Microsoft.MixedReality.Toolkit;
//using Microsoft.MixedReality.Toolkit.Input;
//using Microsoft.MixedReality.Toolkit.Utilities;
//using System.Collections;
//using System.Collections.Generic;
//using Unity.Profiling;
//using UnityEngine;
//public class HandGestureController : MonoBehaviour
//{
//    //private bool ReceivingPlatformHandMesh => handMeshFilter != null;
//    public Microsoft.MixedReality.Toolkit.Utilities.Handedness hand;
//    /// <summary>
//    /// Wrist Transform
//    /// </summary>
//    public Transform Wrist;
//    /// <summary>
//    /// Palm transform
//    /// </summary>
//    public Transform Palm;
//    /// <summary>
//    /// Thumb metacarpal transform  (thumb root)
//    /// </summary>
//    public Transform ThumbRoot;

//    [Tooltip("First finger node is metacarpal joint.")]
//    public bool ThumbRootIsMetacarpal = true;

//    /// <summary>
//    /// Index metacarpal transform (index finger root)
//    /// </summary>
//    public Transform IndexRoot;

//    [Tooltip("First finger node is metacarpal joint.")]
//    public bool IndexRootIsMetacarpal = true;

//    /// <summary>
//    /// Middle metacarpal transform (middle finger root)
//    /// </summary>
//    public Transform MiddleRoot;

//    [Tooltip("First finger node is metacarpal joint.")]
//    public bool MiddleRootIsMetacarpal = true;

//    /// <summary>
//    /// Ring metacarpal transform (ring finger root)
//    /// </summary>
//    public Transform RingRoot;

//    [Tooltip("Ring finger node is metacarpal joint.")]
//    public bool RingRootIsMetacarpal = true;

//    /// <summary>
//    /// Pinky metacarpal transform (pinky finger root)
//    /// </summary>
//    public Transform PinkyRoot;

//    [Tooltip("First finger node is metacarpal joint.")]
//    public bool PinkyRootIsMetacarpal = true;

//    [Tooltip("Hands are typically rigged in 3D packages with the palm transform near the wrist. Uncheck this if your model's palm transform is at the center of the palm similar to Leap API hands.")]
//    public bool ModelPalmAtLeapWrist = true;

//    [Tooltip("Allows the mesh to be stretched to align with finger joint positions.")]
//    public bool DeformPosition = true;

//    [Tooltip("Because bones only exist at their roots in model rigs, the length " +
//      "of the last fingertip bone is lost when placing bones at positions in the " +
//      "tracked hand. " +
//      "This option scales the last bone along its X axis (length axis) to match " +
//      "its bone length to the tracked bone length.")]
//    public bool ScaleLastFingerBone = true;

//    [Tooltip("If non-zero, this vector and the modelPalmFacing vector " +
//    "will be used to re-orient the Transform bones in the hand rig, to " +
//    "compensate for bone axis discrepancies between Leap Bones and model " +
//    "bones.")]
//    public Vector3 ModelFingerPointing = new Vector3(0, 0, 0);

//    [Tooltip("If non-zero, this vector and the modelFingerPointing vector " +
//      "will be used to re-orient the Transform bones in the hand rig, to " +
//      "compensate for bone axis discrepancies between Leap Bones and model " +
//      "bones.")]
//    public Vector3 ModelPalmFacing = new Vector3(0, 0, 0);

//    [SerializeField]
//    [Tooltip("Renderer of the hand mesh")]
//    private SkinnedMeshRenderer handRenderer = null;

//    /// <summary>
//    /// Renderer of the hand mesh.
//    /// </summary>
//    public SkinnedMeshRenderer HandRenderer => handRenderer;

//    private const float ThumbFingerTipLength = 0.02167f;
//    private const float IndexFingerTipLength = 0.01582f;
//    private const float MiddleFingerTipLength = 0.0174f;
//    private const float RingFingerTipLength = 0.0173f;
//    private const float PinkyFingerTipLength = 0.01596f;

//    /// <summary>
//    /// Precalculated fingertip lengths used for scaling the fingertips of the skinnedmesh
//    /// to match with tracked hand fingertip size 
//    /// </summary>
//    private Dictionary<Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint, float> fingerTipLengths = new Dictionary<Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint, float>()
//        {
//            { Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbTip, ThumbFingerTipLength },
//            { Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexTip, IndexFingerTipLength },
//            { Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleTip, MiddleFingerTipLength },
//            { Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingTip, RingFingerTipLength },
//            { Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyTip, PinkyFingerTipLength }
//        };

//    /// <summary>
//    /// Rotation derived from the `modelFingerPointing` and
//    /// `modelPalmFacing` vectors in the RiggedHand inspector.
//    /// </summary>
//    private Quaternion UserBoneRotation
//    {
//        get
//        {
//            if (ModelFingerPointing == Vector3.zero || ModelPalmFacing == Vector3.zero)
//            {
//                return Quaternion.identity;
//            }
//            return Quaternion.Inverse(Quaternion.LookRotation(ModelFingerPointing, -ModelPalmFacing));
//        }
//    }

//    public Material HandMaterial { get; private set; }

//    protected readonly Transform[] riggedVisualJointsArray = new Transform[ArticulatedHandPose.JointCount];

//    // Start is called before the first frame update
//    void Start()
//    {
//        // Ensure hand is not visible until we can update position first time.
//        HandRenderer.enabled = false;

//        // Initialize joint dictionary with their corresponding joint transforms
//        riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.Wrist] = Wrist;
//        riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.Palm] = Palm;

//        // Thumb riggedVisualJointsArray, first node is user assigned, note that there are only 4 riggedVisualJointsArray in the thumb
//        if (ThumbRoot)
//        {
//            if (ThumbRootIsMetacarpal)
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbMetacarpalJoint] = ThumbRoot;
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbProximalJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbMetacarpalJoint);
//            }
//            else
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbProximalJoint] = ThumbRoot;
//            }
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbDistalJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbProximalJoint);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbTip] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbDistalJoint);
//        }
//        // Look up index finger riggedVisualJointsArray below the index finger root joint
//        if (IndexRoot)
//        {
//            if (IndexRootIsMetacarpal)
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexMetacarpal] = IndexRoot;
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexKnuckle] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexMetacarpal);
//            }
//            else
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexKnuckle] = IndexRoot;
//            }
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexMiddleJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexKnuckle);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexDistalJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexMiddleJoint);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexTip] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexDistalJoint);
//        }

//        // Look up middle finger riggedVisualJointsArray below the middle finger root joint
//        if (MiddleRoot)
//        {
//            if (MiddleRootIsMetacarpal)
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleMetacarpal] = MiddleRoot;
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleKnuckle] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleMetacarpal);
//            }
//            else
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleKnuckle] = MiddleRoot;
//            }
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleMiddleJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleKnuckle);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleDistalJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleMiddleJoint);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleTip] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleDistalJoint);
//        }

//        // Look up ring finger riggedVisualJointsArray below the ring finger root joint
//        if (RingRoot)
//        {
//            if (RingRootIsMetacarpal)
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingMetacarpal] = RingRoot;
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingKnuckle] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingMetacarpal);
//            }
//            else
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingKnuckle] = RingRoot;
//            }
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingMiddleJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingKnuckle);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingDistalJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingMiddleJoint);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingTip] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingDistalJoint);
//        }

//        // Look up pinky riggedVisualJointsArray below the pinky root joint
//        if (PinkyRoot)
//        {
//            if (PinkyRootIsMetacarpal)
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyMetacarpal] = PinkyRoot;
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyKnuckle] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyMetacarpal);
//            }
//            else
//            {
//                riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyKnuckle] = PinkyRoot;
//            }
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyMiddleJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyKnuckle);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyDistalJoint] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyMiddleJoint);
//            riggedVisualJointsArray[(int)Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyTip] = RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyDistalJoint);
//        }
//    }

//    private Transform RetrieveChild(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint parentJoint)
//    {
//        Transform parentJointTransform = riggedVisualJointsArray[(int)parentJoint];
//        if (parentJointTransform != null && parentJointTransform.childCount > 0)
//        {
//            return parentJointTransform.GetChild(0);
//        }
//        return null;
//    }

//    public bool isPinching = false;
//    public float pS = 0;

//    private void Update()
//    {
//        HandRenderer.enabled = true; 

//        for (int i = 1; i < ArticulatedHandPose.JointCount; i++)
//        {
//            Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint handJoint = (Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint)i;
//            //// Skip this hand joint if the event data doesn't have an entry for it

//            if (!HandJointUtils.TryGetJointPose(handJoint, hand, out MixedRealityPose handJointPose)) {
//                continue;
//            }

//            Transform jointTransform = riggedVisualJointsArray[i];

//            if (jointTransform != null)
//            {
//                if (handJoint == Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.Palm)
//                {
//                    if (ModelPalmAtLeapWrist && HandJointUtils.TryGetJointPose(Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.Wrist, hand, out MixedRealityPose wristPose))
//                    {
//                        Palm.position = wristPose.Position;
//                    }
//                    else
//                    {
//                        Palm.position = handJointPose.Position;
//                    }
//                    Palm.rotation = handJointPose.Rotation * UserBoneRotation;
//                }
//                else if (handJoint == Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.Wrist)
//                {
//                    if (!ModelPalmAtLeapWrist)
//                    {
//                        Wrist.position = handJointPose.Position;
//                    }
//                }
//                else
//                {
//                    // Finger riggedVisualJointsArray
//                    jointTransform.rotation = handJointPose.Rotation * Reorientation();

//                    if (DeformPosition)
//                    {
//                        jointTransform.position = handJointPose.Position;
//                    }

//                    if (ScaleLastFingerBone &&
//                        (handJoint == Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.ThumbDistalJoint ||
//                        handJoint == Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.IndexDistalJoint ||
//                        handJoint == Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.MiddleDistalJoint ||
//                        handJoint == Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.RingDistalJoint ||
//                        handJoint == Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint.PinkyDistalJoint))
//                    {
//                        ScaleFingerTip(jointTransform, handJoint + 1, jointTransform.position);
//                    }
//                }
//            }

//            // Update the hand material
//            float pinchStrength = HandPoseUtils.CalculateIndexPinch(hand);

//            // Hand Curl Properties: 
//            float indexFingerCurl = HandPoseUtils.IndexFingerCurl(hand);
//            float middleFingerCurl = HandPoseUtils.MiddleFingerCurl(hand);
//            float ringFingerCurl = HandPoseUtils.RingFingerCurl(hand);
//            float pinkyFingerCurl = HandPoseUtils.PinkyFingerCurl(hand);

//            float gripStrength = indexFingerCurl + middleFingerCurl + ringFingerCurl + pinkyFingerCurl;
//            gripStrength *= 0.25f;
//            gripStrength = gripStrength > 0.8f ? 1.0f : gripStrength;

//            pinchStrength = Mathf.Pow(Mathf.Max(pinchStrength, gripStrength), 2.0f);
//            pS = pinchStrength;
//            if (pinchStrength > 0.8 && pinchStrength < 1)
//            {
//                isPinching = true;
//            }
//            else
//            {
//                isPinching = false;
//            }
//        }
//    }

//    private Quaternion Reorientation()
//    {
//        return Quaternion.Inverse(Quaternion.LookRotation(ModelFingerPointing, -ModelPalmFacing));
//    }

//    private void ScaleFingerTip(Transform jointTransform, Microsoft.MixedReality.Toolkit.Utilities.TrackedHandJoint fingerTipJoint, Vector3 boneRootPos)
//    {
//        // Set fingertip base bone scale to match the bone length to the fingertip.
//        // This will only scale correctly if the model was constructed to match
//        // the standard "test" edit-time hand model from the LeapMotion TestHandFactory.
//        if (!HandJointUtils.TryGetJointPose(fingerTipJoint, hand, out MixedRealityPose pose))
//        {
//            return;
//        }

//        var boneTipPos = pose.Position;
//        var boneVec = boneTipPos - boneRootPos;

//        if (transform.lossyScale.x != 0f && transform.lossyScale.x != 1f)
//        {
//            boneVec /= transform.lossyScale.x;
//        }
//        var newScale = jointTransform.transform.localScale;
//        var lengthComponentIdx = GetLargestComponentIndex(ModelFingerPointing);
//        newScale[lengthComponentIdx] = boneVec.magnitude / fingerTipLengths[fingerTipJoint];
//        jointTransform.transform.localScale = newScale;
//    }

//    private int GetLargestComponentIndex(Vector3 pointingVector)
//    {
//        var largestValue = 0f;
//        var largestIdx = 0;
//        for (int i = 0; i < 3; i++)
//        {
//            var testValue = pointingVector[i];
//            if (Mathf.Abs(testValue) > largestValue)
//            {
//                largestIdx = i;
//                largestValue = Mathf.Abs(testValue);
//            }
//        }
//        return largestIdx;
//    }
//}
