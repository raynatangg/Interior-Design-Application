//using UnityEngine;

//public class PunAzureSpatialAnchorManager : MonoBehaviour
//{
//    private AzureSpatialAnchorManager azureSpatialAnchorManager;

//    private void Awake()
//    {
//        // Cache references
//        azureSpatialAnchorManager = GetComponent<AzureSpatialAnchorManager>();

//#if UNITY_WSA
//        // Subscribe to events
//        azureSpatialAnchorManager.OnSuccessfulAnchorUploadCallback += OnSuccessfulAnchorUploadHandler;

//        // Enable PUN feature
//        azureSpatialAnchorManager.IsPunEnabled = true;
//#endif
//    }

//    private void OnSuccessfulAnchorUploadHandler(string _identifier)
//    {
//        //photonView.RPC("PunRPC_OnSuccessfulAnchorUpload", RpcTarget.Others, _identifier);
//    }

//    //[PunRPC]
//    private void PunRPC_OnSuccessfulAnchorUpload(string _identifier)
//    {
//#if UNITY_WSA && !UNITY_EDITOR
//        if (azureSpatialAnchorManager.currentCloudAnchor == null)
//        {
//            Debug.Log("Received Command to locate Spatial Anchor!");

//        StartCoroutine(azureSpatialAnchorManager.BeforeFindAzureAnchor(_identifier));
//        }
//#elif UNITY_WSA && UNITY_EDITOR
//        azureSpatialAnchorManager.MockAnchorReceived();
//#endif
//    }

//    public void SubscribeToOnboardingManager(OnboardingManager _onboardingManager)
//    {
//        _onboardingManager.OnStartCallback += OnStart;
//    }

//    private void OnStart()
//    {
//        //photonView.RPC("PunRPC_OnStart", RpcTarget.All);
//    }

//    //[PunRPC]
//    private void PunRPC_OnStart()
//    {
//#if UNITY_WSA
//        if (azureSpatialAnchorManager.onboardingManager != null)
//            azureSpatialAnchorManager.onboardingManager.ShowContentAll();
//#endif
//    }
//}
