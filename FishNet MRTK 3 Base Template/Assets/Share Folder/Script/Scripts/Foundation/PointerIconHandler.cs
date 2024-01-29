//using UnityEngine;
//using Microsoft.MixedReality.Toolkit.Input;
//using Microsoft.MixedReality.Toolkit;
//using Microsoft.MixedReality.Toolkit.Utilities;
//using System;

//public class PointerIconHandler : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static PointerIconHandler _Instance;
//    public static PointerIconHandler Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<PointerIconHandler>();

//            return _Instance;
//        }
//    }
//    #endregion

//    [SerializeField] Vector3 onHandRayOffset;
//    [SerializeField] Vector3 onPointerOffset;

//    [Space(10)]

//    public GameObject deletePrefab;

//    bool isDeleteMode = false;

//    GameObject left_pointer;
//    Transform leftHandRayCursor;
//    Transform leftHandPointCursor;
//    GameObject right_pointer;
//    Transform rightHandRayCursor;
//    Transform rightHandPointCursor;

//    public void UpdateIconState(bool _state)
//    {
//        isDeleteMode = _state;

//        if (!isDeleteMode)
//        {
//            if (right_pointer != null)
//                Destroy(right_pointer);

//            if (left_pointer != null)
//                Destroy(left_pointer);
//        }
//    }

//    private void Update()
//    {
//        if (isDeleteMode)
//        {
//            #region Left Hand
//            var leftHandPointers = PointerUtils.GetPointers<IMixedRealityPointer>(Handedness.Left, InputSourceType.Hand);
//            bool leftHandIsPointer = true;

//            foreach (var pointer in leftHandPointers)
//            {
//                try
//                {
//                    if (pointer.BaseCursor.GameObjectReference.GetComponent<AnimatedCursor>() != null)
//                    {
//                        if (pointer.BaseCursor.GameObjectReference.transform.GetChild(0).gameObject.activeSelf)
//                        {
//                            if (pointer.BaseCursor.GameObjectReference.transform.GetChild(0).GetComponent<Animator>() == null)
//                            {
//                                //Debug.Log("Far Cursor active now!");

//                                leftHandIsPointer = false;

//                                if (left_pointer == null)
//                                    left_pointer = Instantiate(deletePrefab);
//                                left_pointer.transform.localPosition = onHandRayOffset;

//                                leftHandRayCursor = pointer.BaseCursor.GameObjectReference.transform;
//                                break;
//                            }
//                        }
//                        else
//                        {
//                            //Debug.Log("Near Cursor active now!");

//                            leftHandIsPointer = true;

//                            if (left_pointer == null)
//                                left_pointer = Instantiate(deletePrefab);
//                            left_pointer.transform.localPosition = onPointerOffset;
//                        }
//                    }
//                    else if (pointer.BaseCursor.GameObjectReference.GetComponent<FingerCursor>() != null)
//                    {
//                        leftHandPointCursor = pointer.BaseCursor.GameObjectReference.transform;
//                        break;
//                    }
//                }
//                catch (Exception e)
//                {

//                }
//            }

//            if (leftHandIsPointer)
//            {
//                if (leftHandPointCursor != null)
//                    left_pointer.transform.SetParent(leftHandPointCursor.GetChild(0).GetChild(0), false);
//            }
//            else
//            {
//                if (leftHandRayCursor != null)
//                    left_pointer.transform.SetParent(leftHandRayCursor, false);
//            }
//            #endregion

//            #region Right Hand
//            var rightHandPointers = PointerUtils.GetPointers<IMixedRealityPointer>(Handedness.Right, InputSourceType.Hand);
//            bool rightHandIsPointer = true;

//            foreach (var pointer in rightHandPointers)
//            {
//                try
//                {
//                    if (pointer.BaseCursor.GameObjectReference.GetComponent<AnimatedCursor>() != null)
//                    {
//                        if (pointer.BaseCursor.GameObjectReference.transform.GetChild(0).gameObject.activeSelf)
//                        {
//                            if (pointer.BaseCursor.GameObjectReference.transform.GetChild(0).GetComponent<Animator>() == null)
//                            {
//                                //Debug.Log("Far Cursor active now!");

//                                rightHandIsPointer = false;

//                                if (right_pointer == null)
//                                    right_pointer = Instantiate(deletePrefab);
//                                right_pointer.transform.localPosition = onHandRayOffset;

//                                rightHandRayCursor = pointer.BaseCursor.GameObjectReference.transform;
//                                break;
//                            }
//                        }
//                        else
//                        {
//                            //Debug.Log("Near Cursor active now!");

//                            rightHandIsPointer = true;

//                            if (right_pointer == null)
//                                right_pointer = Instantiate(deletePrefab);
//                            right_pointer.transform.localPosition = onPointerOffset;
//                        }
//                    }
//                    else if (pointer.BaseCursor.GameObjectReference.GetComponent<FingerCursor>() != null)
//                    {
//                        rightHandPointCursor = pointer.BaseCursor.GameObjectReference.transform;
//                        break;
//                    }
//                }
//                catch (Exception e)
//                {

//                }
//            }

//            if (rightHandIsPointer)
//            {
//                if (rightHandPointCursor != null)
//                    right_pointer.transform.SetParent(rightHandPointCursor.GetChild(0).GetChild(0), false);
//            }
//            else
//            {
//                if (rightHandRayCursor != null)
//                    right_pointer.transform.SetParent(rightHandRayCursor, false);
//            }
//            #endregion
//        }
//    }
//}   
