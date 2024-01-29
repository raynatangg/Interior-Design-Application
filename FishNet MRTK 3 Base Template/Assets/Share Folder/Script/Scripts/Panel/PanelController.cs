//using Microsoft.MixedReality.Toolkit.UI;
//using Microsoft.MixedReality.Toolkit.Utilities;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class PanelController : MonoBehaviour
//{
//    [SerializeField] private ForceInteractableToggle pinToggle;
//    [SerializeField] private Transform parent;
//    [SerializeField] private Billboard billboard;

//    [Header("Hand Menu Offset")]
//    [SerializeField] private Vector3 leftHandLocalOffset;
//    [SerializeField] private Vector3 rightHandLocalOffset;

//    private Handedness currentHandedness;

//    private void OnEnable()
//    {
//        pinToggle.ForceToggle(false);
//    }

//    public void OnPinButtonToggled(bool isToggled)
//    {
//        if (isToggled)
//        {
//            transform.parent = null;
//            billboard.enabled = true;
//        }
//        else
//        {
//            billboard.enabled = false;
//            transform.parent = parent;

//            UpdatePanelOffset();
//        }
//    }

//    public void UpdateCurrentHandedness(Handedness handedness)
//    {
//        currentHandedness = handedness;
//        UpdatePanelOffset();
//    }

//    private void UpdatePanelOffset()
//    {
//        if (pinToggle.IsToggled())
//            return;

//        switch (currentHandedness)
//        {
//            case Handedness.Left:
//                transform.localPosition = leftHandLocalOffset;
//                break;
//            case Handedness.Right:
//                transform.localPosition = rightHandLocalOffset;
//                break;
//        }

//        transform.localRotation = Quaternion.identity;
//    }
//}
