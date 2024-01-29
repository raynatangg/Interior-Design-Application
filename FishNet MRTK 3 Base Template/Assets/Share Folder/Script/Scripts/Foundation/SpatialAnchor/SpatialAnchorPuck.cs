//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using TMPro;
//using Microsoft.MixedReality.Toolkit.UI;
//using Microsoft.MixedReality.Toolkit.Utilities.Solvers;

//public class SpatialAnchorPuck : MonoBehaviour
//{
//    public ObjectManipulator objectManipulator;
//    [SerializeField] private Animator puckAnimator;
//    [SerializeField] private TextMeshPro processText;
//    [SerializeField] private Interactable confirmButton;

//    private void Start()
//    {
//        if (objectManipulator == null)
//            objectManipulator = GetComponent<ObjectManipulator>();

//        if (puckAnimator == null)
//            puckAnimator = GetComponent<Animator>();

//        if (processText == null)
//            processText = GetComponentInChildren<TextMeshPro>();

//        if (confirmButton == null)
//            confirmButton = GetComponentInChildren<Interactable>();

//        objectManipulator.OnManipulationStarted.AddListener(DisableSolvers);
//    }

//    private void DisableSolvers(ManipulationEventData arg0)
//    {
//        /// <Summary>
//        /// Once Anchor Puck has been grabbed, disable all relevant components that follows the user
//        /// <Summary>
//        gameObject.GetComponent<SolverHandler>().enabled = false;
//        gameObject.GetComponent<RadialView>().enabled = false;
//        gameObject.GetComponent<FollowMeToggle>().enabled = false;

//        if (InstructionManager.Instance != null)
//            InstructionManager.Instance.DisableInstructionPanel();
//        else
//            Debug.LogWarning("InstructionManager Instance not found!");
//    }

//    public void DisableSolvers()
//    {
//        gameObject.GetComponent<SolverHandler>().enabled = false;
//        gameObject.GetComponent<RadialView>().enabled = false;
//        gameObject.GetComponent<FollowMeToggle>().enabled = false;
//    }

//    public void EnableSolvers()
//    {
//        gameObject.GetComponent<SolverHandler>().enabled = true;
//        gameObject.GetComponent<RadialView>().enabled = true;
//        gameObject.GetComponent<FollowMeToggle>().enabled = true;
//    }

//    public void SetAnchorState(string _process)
//    {
//        confirmButton.gameObject.SetActive(false);

//        switch (_process)
//        {
//            case "PlacingStatic":
//                puckAnimator.SetInteger("State", 0);
//                processText.text = "";
//                break;

//            case "PlacingIdle (Init)":
//                puckAnimator.SetInteger("State", 1);
//                processText.text = "";
//                break;

//            case "PlacingIdle":
//                confirmButton.gameObject.SetActive(true);
//                puckAnimator.SetInteger("State", 1);
//                processText.text = "";
//                break;

//            case "PlacingUploading":
//                objectManipulator.enabled = false;
//                puckAnimator.SetInteger("State", 2);
//                processText.text = "Anchor Processing";
//                break;

//            case "Placing (Insufficient Data)":
//                processText.text = "Scan your environment slowly\n to collect more data!";
//                break;

//            case "PlacingUploadSuccess":
//                puckAnimator.SetInteger("State", 3);
//                processText.text = "Anchor Placed!";
//                break;

//            case "ReceivingStatic":
//                objectManipulator.enabled = false;
//                puckAnimator.SetInteger("State", 4);
//                processText.text = "";
//                break;

//            case "ReceivingSuccess":
//                puckAnimator.SetInteger("State", 5);
//                processText.text = "Anchor Received!";
//                break;
//        }
//    }

//    public void DisableAfterAnimationEnd()
//    {
//        this.gameObject.SetActive(false);

//        //Only enables OnboardingManager after animation ends
//        AnchorContentController.Instance.onboarding.SetActive(true);

//        // If the session has already started/is mid-way, local OnboardingManager also start
//        //if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("HasStarted"))
//        //{
//        //    if (bool.Parse(PhotonNetwork.CurrentRoom.CustomProperties["HasStarted"].ToString()))
//        //        AzureSpatialAnchorManager.Instance.onboardingManager.ShowContentAll();
//        //}

//        //If Singleplayer, skip Onboarding process
//        if (ProjectSettingsManager.Instance.experienceType == ProjectSettingsManager.ExperienceType.Singleplayer)
//        {
//#if UNITY_WSA
//            AzureSpatialAnchorManager.Instance.onboardingManager.ShowContentAll();
//#endif
//        }
//    }
//}