//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using Microsoft.MixedReality.Toolkit.UI;
//using TMPro;
//public class OnboardingManager : MonoBehaviour
//{
//    public Interactable startButton;

//    public delegate void OnboardingManagerDelegate();

//    private void Start()
//    {
//        startButton.OnClick.AddListener(ShowContent);
//    }

//    public void ShowContent()
//    {
//        OnStartCallback?.Invoke();

//        // Saves current session's HasStarted to server
//        //ApplicationStateManager.Instance.SaveCustomProperties("HasStarted", "true");
//    }

//    public void ShowContentAll()
//    {
//#if UNITY_WSA
//        AnchorContentController.Instance.ShowContent(AzureSpatialAnchorManager.Instance.onboardingManager.transform);
//#endif
//        AnchorManagersController.Instance.SetAllPlayersTransformToContent();

//#if UNITY_WSA
//        AzureSpatialAnchorManager.Instance.onboardingManager = null;
//#endif
//        Destroy(this.gameObject);
//    }

//    public event OnboardingManagerDelegate OnStartCallback;
//}
