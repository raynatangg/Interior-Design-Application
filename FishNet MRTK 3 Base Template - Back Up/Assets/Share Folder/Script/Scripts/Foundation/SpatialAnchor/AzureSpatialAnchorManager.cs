//#if UNITY_WSA
//using Microsoft.Azure.SpatialAnchors;
//using Microsoft.Azure.SpatialAnchors.Unity;
//#endif
//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using UnityEngine;
//using Microsoft.MixedReality.Toolkit.Utilities.Solvers;
//using Microsoft.MixedReality.Toolkit.UI;
//using System.Collections;


//public class AzureSpatialAnchorManager : Singleton<AzureSpatialAnchorManager>
//{
//#if UNITY_WSA

//    [Header("Anchoring")]
//    [SerializeField] private SpatialAnchorPuck spatialAnchorPuck;
//    private string currentSessionAnchorIdentifier;
//#if UNITY_EDITOR
//    [Help("This Game Object spawns on Spatial Anchor placed/received", UnityEditor.MessageType.Info)]
//#endif
//    public GameObject onboardingPrefab;
//    [HideInInspector] public OnboardingManager onboardingManager;

//#region Local Client Anchor Functions

//    private void Start()
//    {
//#if !UNITY_EDITOR
//        if (ProjectSettingsManager.Instance.experienceType == ProjectSettingsManager.ExperienceType.Multiplayer)
//            anchorLocateCriteria = new AnchorLocateCriteria();
//#endif
//        spatialAnchorPuck.gameObject.SetActive(false);
//    }

//    public void InitializeStartAnchoring()
//    {
//#if !UNITY_EDITOR
//        if (ProjectSettingsManager.Instance.experienceType == ProjectSettingsManager.ExperienceType.Multiplayer)
//            StartAzureSession();
//        else
//            StartAnchoring();
//#else
//        // First person in the Photon Room places anchor, while others wait to receive RPC command to search for anchor (Editor Testing)
//        Debug.Log("Unity Editor Detected, calling UnityEditor methods only");

//        if (IsFirstUser())
//            StartAnchoring();
//        else
//            InstructionManager.Instance.ShowInstructionPanel("WaitForSpatialAnchor");
//#endif
//    }

//    private void StartAnchoring()
//    {
//        /// <Summary>
//        /// Shows Spatial Anchor Puck
//        /// <Summary>
//        InstructionManager.Instance.ShowInstructionPanel("PlaceSpatialAnchor");

//        spatialAnchorPuck.EnableSolvers();
//        spatialAnchorPuck.gameObject.SetActive(true);
//        spatialAnchorPuck.SetAnchorState("PlacingIdle (Init)");
//    }

//    public void ConfirmSpatialAnchor()
//    {
//        /// <Summary>
//        /// Called from Confirm Button in Anchor Puck
//        /// When called, instanstiates an OnboardingPrefab at AnchorPuck's location and caches the gameObject to AnchorContentController to update the ContentContainer's location
//        /// </Summary>

//        GameObject onboarding = Instantiate(onboardingPrefab, AnchorContentController.Instance.gameObject.transform);
//        onboarding.SetActive(false);
//        onboarding.transform.SetPositionAndRotation(spatialAnchorPuck.gameObject.transform.position, spatialAnchorPuck.gameObject.transform.rotation);
//        onboardingManager = onboarding.GetComponent<OnboardingManager>();
//        GetComponent<PunAzureSpatialAnchorManager>().SubscribeToOnboardingManager(onboardingManager);

//        if (AnchorContentController.Instance != null)
//        {
//            AnchorContentController.Instance.onboarding = onboarding;

//#if !UNITY_EDITOR
//            if (ProjectSettingsManager.Instance.experienceType == ProjectSettingsManager.ExperienceType.Multiplayer) {
//                CreateAzureAnchor(spatialAnchorPuck.gameObject);
//                spatialAnchorPuck.SetAnchorState("PlacingUploading");
//            } else
//            { 
//                //Singleplayer Spatial Anchor means no need for Azure Spatial Anchor, simply set the ContentContainer to the SpatialAnchorPuck location
//                spatialAnchorPuck.SetAnchorState("PlacingUploadSuccess"); 
//            }
//#else
//            MockAnchorConfirm();
//#endif
//        }
//        else
//            Debug.LogError("AnchorContentController Instance not found!");
//    }

//    IEnumerator SpatialAnchorInsufficientData(float _delay)
//    {
//        yield return new WaitForSeconds(_delay);

//        spatialAnchorPuck.SetAnchorState("Placing (Insufficient Data)");
//    }

//    public IEnumerator BeforeFindAzureAnchor(string _identifier)
//    {
//        spatialAnchorPuck.SetAnchorState("ReceivingStatic");
//        ///<Summary>
//        ///This coroutine is to ensure clients receiving anchor has Azure session successfully started before attempting to retrieve anchor
//        ///</Summary>
//        yield return new WaitForSeconds(1f);

//        if (cloudSpatialAnchorManager != null)
//        {
//            if (cloudSpatialAnchorManager.Session != null && cloudSpatialAnchorManager.IsSessionStarted)
//            {
//                FindAzureAnchor(_identifier);
//            }
//        }
//        else
//            StartCoroutine(BeforeFindAzureAnchor(_identifier));
//    }

//    public void AnchorLocated(object sender, AnchorLocatedEventArgs args)
//    {
//        /// <Summary>
//        /// Called when Azure Anchor is located in user's physical space
//        /// </Summary>

//        switch (args.Status)
//        {
//            case LocateAnchorStatus.Located:
//                Debug.Log("Anchor Located!");
//                InstructionManager.Instance.ShowInstructionPanel("SpaceMatched");

//                // Receiving Client caches anchor information
//                currentCloudAnchor = args.Anchor;

//                // Allow animation of successful anchor located on position
//                spatialAnchorPuck.DisableSolvers();
//                spatialAnchorPuck.gameObject.SetActive(true);
//                spatialAnchorPuck.gameObject.AddComponent<CloudNativeAnchor>().CloudToNative(currentCloudAnchor);
//                spatialAnchorPuck.SetAnchorState("ReceivingSuccess");

//                // Spawns a OnboardingPrefab locally
//                AnchorContentController.Instance.onboarding = Instantiate(onboardingPrefab, AnchorContentController.Instance.gameObject.transform);
//                AnchorContentController.Instance.onboarding.SetActive(false);
//                AnchorContentController.Instance.onboarding.transform.SetPositionAndRotation(spatialAnchorPuck.transform.position, spatialAnchorPuck.transform.rotation);
//                onboardingManager = AnchorContentController.Instance.onboarding.GetComponent<OnboardingManager>();

//                // Updates all Player Crystal parent to OnboardingPrefab transform
//                AnchorManagersController.Instance.SetAllPlayersTransformToContent(onboardingManager.transform);

//                //Set the Onboarding gameObject
//                GetComponent<PunAzureSpatialAnchorManager>().SubscribeToOnboardingManager(onboardingManager);

//                //Stop Azure Session
//                cloudSpatialAnchorManager.StopSession();
//                break;

//            case LocateAnchorStatus.NotLocated:
//                if (InstructionManager.Instance != null)
//                    InstructionManager.Instance.ShowInstructionPanel("MatchSpace");

//                Debug.Log("Still searching for anchor, please scan around your environment slowly");
//                break;
//        }
//    }

//#endregion

//#region Azure Spatial Anchor Functions

//    public SpatialAnchorManager cloudSpatialAnchorManager;
//    [HideInInspector] public CloudSpatialAnchor currentCloudAnchor;
//    private AnchorLocateCriteria anchorLocateCriteria;
//    private CloudSpatialAnchorWatcher currentWatcher;

//    private readonly Queue<Action> dispatchQueue = new Queue<Action>();

//    private async void StartAzureSession()
//    {
//        Debug.Log("Starting Azure session");

//        if (cloudSpatialAnchorManager.Session == null)
//        {
//            // Creates a new session if one does not exist
//            await cloudSpatialAnchorManager.CreateSessionAsync();
//        }

//        // Starts the session if not already started
//        await cloudSpatialAnchorManager.StartSessionAsync();

//        Debug.Log("Azure session started successfully");

//        //First person in the Photon Room places anchor, while others wait to receive RPC command to search for anchor
//        if (IsFirstUser())
//            StartAnchoring();
//        else
//            InstructionManager.Instance.ShowInstructionPanel("WaitForSpatialAnchor");

//        cloudSpatialAnchorManager.AnchorLocated += AnchorLocated;
//    }

//    private async void CreateAzureAnchor(GameObject theObject)
//    {
//        // First we create a native XR anchor at the location of the object in question
//        theObject.CreateNativeAnchor();

//        await Task.Delay(1000);

//        // Then we create a new local cloud anchor
//        CloudSpatialAnchor localCloudAnchor = new CloudSpatialAnchor();

//        // Now we set the local cloud anchor's position to the native XR anchor's position
//        localCloudAnchor.LocalAnchor = await theObject.FindNativeAnchor().GetPointer();

//        /*
//        // Check to see if we got the local XR anchor pointer
//        if (localCloudAnchor.LocalAnchor == IntPtr.Zero)
//        {
//            Debug.Log("Didn't get the local anchor...");
//            return;
//        }
//        else
//        {
//            Debug.Log("Local anchor created");
//        }
//        */

//        localCloudAnchor.Expiration = DateTimeOffset.Now.AddDays(1);

//        // Save anchor to cloud
//        while (!cloudSpatialAnchorManager.IsReadyForCreate)
//        {
//            await Task.Delay(330);
//            float createProgress = cloudSpatialAnchorManager.SessionStatus.RecommendedForCreateProgress;
//            QueueOnUpdate(new Action(() => Debug.Log($"Move your device to capture more environment data: {createProgress:0%}")));

//            StartCoroutine(SpatialAnchorInsufficientData(5f)); //Insufficient environment data will result in AnchorPuck's label to instruct the user to scan around their environment
//        }

//        bool success;

//        try
//        {
//            Debug.Log("Creating Azure anchor");

//            // Actually save
//            await cloudSpatialAnchorManager.CreateAnchorAsync(localCloudAnchor);

//            // Store
//            currentCloudAnchor = localCloudAnchor;
//            localCloudAnchor = null;

//            // Success?
//            success = currentCloudAnchor != null;

//            if (success)
//            {
//                spatialAnchorPuck.SetAnchorState("PlacingUploadSuccess");
//                Debug.Log($"Azure anchor ID: '{currentCloudAnchor.Identifier}' created, sending identifier to other clients!");

//                OnSuccessfulAnchorUpload(currentCloudAnchor.Identifier);

//                // Saves current session's spatial anchor identifier to the server
//                //ApplicationStateManager.Instance.SaveCustomProperties("AzureSpatialAnchorIdentifier", currentCloudAnchor.Identifier);
//            }
//            else
//            {
//                Debug.Log($"Failed to save cloud anchor to Azure");
//            }
//        }
//        catch (Exception ex)
//        {
//            Debug.Log(ex.ToString());
//        }
//    }

//    public void FindAzureAnchor(string _ID = "")
//    {
//        ///<summary>
//        /// When receive command to FindAzureAnchor, user sees "Match Space" but in the background, the system is still retrieving the anchor data
//        /// This is to reduce unnecessary instructions for user, and also helps device to quickly pick up and match their space since user has been scanning around
//        /// </summary>
//        InstructionManager.Instance.ShowInstructionPanel("MatchSpace");

//        currentSessionAnchorIdentifier = _ID;

//        // Set up list of anchor IDs to locate
//        List<string> anchorsToFind = new List<string>();
//        anchorsToFind.Add(currentSessionAnchorIdentifier);
//        anchorLocateCriteria.Identifiers = anchorsToFind.ToArray();
//        Debug.Log($"Azure anchor ID: '{currentSessionAnchorIdentifier}' received. Looking for anchor in space now!");

//        // Start watching for Anchors
//        if ((cloudSpatialAnchorManager != null) && (cloudSpatialAnchorManager.Session != null))
//        {
//            currentWatcher = cloudSpatialAnchorManager.Session.CreateWatcher(anchorLocateCriteria);
//            Debug.Log("Azure Spatial Anchor Watcher created, locating anchor in physical space.");
//        }
//        else
//        {
//            Debug.Log("Attempt to create Azure Spatial Anchor Watcher failed, no session exists");
//            currentWatcher = null;
//        }
//    }

//    private void QueueOnUpdate(Action updateAction)
//    {
//        lock (dispatchQueue)
//        {
//            dispatchQueue.Enqueue(updateAction);
//        }
//    }
//#endregion

//#region Photon Events
//    private bool isPunEnabled;
//    public bool IsPunEnabled
//    {
//        set => isPunEnabled = value;
//    }
//    public delegate void AzureSpatialAnchorManagerDelegate(string anchorIdentifier);

//    bool IsFirstUser()
//    {
//        //if (PhotonNetwork.LocalPlayer.ActorNumber == 1)
//        //    return true;
//        //else
//            return false;
//    }

//    public void OnSuccessfulAnchorUpload(string _identifier)
//    {
//        currentSessionAnchorIdentifier = _identifier;

//        //On Successful upload, send identifier to other clients
//        if (isPunEnabled)
//            OnSuccessfulAnchorUploadCallback?.Invoke(currentSessionAnchorIdentifier);

//        //Updates all Player Crystal to SpatialAnchorBeforeBegin
//        AnchorManagersController.Instance.SetAllPlayersTransformToContent(onboardingManager.transform);
//    }

//    public void SyncAzureSpatialAnchorIdentifier()
//    {
//        /// <summary>
//        /// If the current room contains key "AzureSpatialAnchorIdentifier", means there is an anchor placed and the session is midway
//        /// </summary>
//        string identifier = "";

////        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("AzureSpatialAnchorIdentifier"))
////        {
////            identifier = PhotonNetwork.CurrentRoom.CustomProperties["AzureSpatialAnchorIdentifier"].ToString();
////#if !UNITY_EDITOR
////        ///<summary>
////        /// When receive command to FindAzureAnchor, user sees "Match Space" but in the background, the system is still retrieving the anchor data
////        /// This is to reduce unnecessary instructions for user, and also helps device to quickly pick up and match their space since user has been scanning around
////        /// </summary>
////        InstructionManager.Instance.ShowInstructionPanel("MatchSpace");

////        StartCoroutine(BeforeFindAzureAnchor(identifier));
////#else
////        MockAnchorReceived();
////#endif
////        }
//    }

//    public event AzureSpatialAnchorManagerDelegate OnSuccessfulAnchorUploadCallback;
//#endregion

//#region Unity Editor Anchoring
//#if UNITY_EDITOR
//    public void MockAnchorConfirm()
//    {
//        Debug.Log("Unity Editor detected, sending mock identifier to all clients. Warning: HL2 Devices will also receive mock identifier");
//        spatialAnchorPuck.SetAnchorState("PlacingUploadSuccess");

//        OnSuccessfulAnchorUpload("EditorOnly");

//        // Saves current session's spatial anchor identifier to the server
//        //ApplicationStateManager.Instance.SaveCustomProperties("AzureSpatialAnchorIdentifier", "EditorOnly");
//    }

//    public void MockAnchorReceived()
//    {
//        // Testing in Unity Editor allows us to simulate retrival of Spatial anchor
//        Debug.Log("Unity Editor detected, going to place simulated anchor");
//        InstructionManager.Instance.ShowInstructionPanel("SpaceMatched");

//        // Allow animation of successful anchor located
//        spatialAnchorPuck.DisableSolvers();
//        spatialAnchorPuck.gameObject.transform.position = Vector3.forward;
//        spatialAnchorPuck.gameObject.SetActive(true);
//        spatialAnchorPuck.SetAnchorState("ReceivingSuccess");

//        GameObject onboarding = Instantiate(onboardingPrefab, AnchorContentController.Instance.gameObject.transform);
//        onboarding.SetActive(false);
//        onboarding.transform.position = Vector3.forward;
//        onboardingManager = onboarding.GetComponent<OnboardingManager>();
//        GetComponent<PunAzureSpatialAnchorManager>().SubscribeToOnboardingManager(onboardingManager);

//        AnchorContentController.Instance.onboarding = onboarding;

//        //Updates all Player Crystal to ContentContainer
//        AnchorManagersController.Instance.SetAllPlayersTransformToContent(onboardingManager.transform);

//        GetComponent<PunAzureSpatialAnchorManager>().SubscribeToOnboardingManager(onboardingManager);
//    }
//#endif
//#endregion

//#endif
//}