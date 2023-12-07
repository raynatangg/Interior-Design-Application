//using Microsoft.MixedReality.Toolkit.Input;
//using Microsoft.MixedReality.Toolkit.UI;
//using Microsoft.MixedReality.Toolkit.UI.BoundsControl;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Events;

//public class LineReferences : MonoBehaviour
//{
//    [SerializeField] private LineRenderer line;
//    [SerializeField] private BoxCollider boxCollider;

//    [SerializeField] private MinMaxScaleConstraint minMaxScaleConstraint;
//    [SerializeField] private MoveAxisConstraint moveAxisConstraint;
//    [SerializeField] private RotationAxisConstraint rotationAxisConstraint;

//    [SerializeField] private NearInteractionGrabbable nearInteractionGrabbable;
//    [SerializeField] private ObjectManipulator objectManipulator;
//    [SerializeField] private BoundsControl boundsControl;

//    private bool initialised = false;

//    public LineRenderer Line { get { return line; } }

//    public void InitialiseBounds(Vector3 centre, Vector3 size, UnityAction<ManipulationEventData> onLineDeleted)
//    {
//        boxCollider.size = size;
//        boxCollider.center = centre;

//        boundsControl.BoundsOverride = boxCollider;
//        objectManipulator.OnManipulationStarted.AddListener(onLineDeleted);

//        initialised = true;

//        if (LineDrawTest.Instance.ShowBounds)
//            ShowBounds(true);
//    }

//    public void ShowBounds(bool showBounds)
//    {
//        if (!initialised)
//        {
//            Debug.LogWarning("Line not yet initialised");
//            return;
//        }

//        if (showBounds)
//        {
//            boxCollider.enabled = showBounds;

//            minMaxScaleConstraint.enabled = showBounds;
//            moveAxisConstraint.enabled = showBounds;
//            rotationAxisConstraint.enabled = showBounds;

//            nearInteractionGrabbable.enabled = showBounds;
//            objectManipulator.enabled = showBounds;
//            boundsControl.enabled = showBounds;
//        }
//        else
//        {
//            boundsControl.enabled = showBounds;
//            objectManipulator.enabled = showBounds;
//            nearInteractionGrabbable.enabled = showBounds;

//            rotationAxisConstraint.enabled = showBounds;
//            moveAxisConstraint.enabled = showBounds;
//            minMaxScaleConstraint.enabled = showBounds;

//            boxCollider.enabled = showBounds;
//        }
//    }
//}
