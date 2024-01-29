//using System;
//using UnityEngine;
//using System.Collections;
//using Microsoft.Azure.ObjectAnchors.Unity;
//using System.Collections.Generic;

//public class AnchorManagersController : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static AnchorManagersController _Instance;
//    public static AnchorManagersController Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<AnchorManagersController>();

//            return _Instance;
//        }
//    }
//    #endregion

//    [Header("Managers")]
//    public GameObject qrCodeManager;
//    public DateTimeOffset startTime; //To cross reference for QR Code timestamps because their data persists till device restart and not within application
//    private bool qrLock = false; //To prevent continuous QR Code transform from overriding ContentContainer transform

//    public GameObject spatialAnchorManager;
//    public GameObject objectAnchorManager;
//    public GameObject imageAnchorManager;

//    private void Awake()
//    {
//        startTime = DateTime.Now;

//        qrCodeManager.SetActive(false);
//        spatialAnchorManager.SetActive(false);
//        objectAnchorManager.SetActive(false);
//        //imageAnchorManager.SetActive(false);

//        if (!ProjectSettingsManager.Instance.hasLobbySystem)
//            InitializeAnchoring();
//    }

//    private void Start()
//    {
//        //Disables HandMenu till anchoring is done
//        ProjectSettingsManager.Instance.handMenu.SetActive(false);
//    }

//    public void InitializeAnchoring()
//    {
//        switch (ProjectSettingsManager.Instance.anchorMode)
//        {
//            case ProjectSettingsManager.AnchorMode.Spatial:
//                spatialAnchorManager.SetActive(true);
//                break;

//            case ProjectSettingsManager.AnchorMode.QRCode:
//                qrCodeManager.SetActive(true);
//                break;

//            case ProjectSettingsManager.AnchorMode.Object:
//                objectAnchorManager.SetActive(true);
//                break;

//            case ProjectSettingsManager.AnchorMode.Image:
//                imageAnchorManager.SetActive(true);
//                break;
//        }
//    }

//    public void EnableStartAnchoring()
//    {
//        switch (ProjectSettingsManager.Instance.anchorMode)
//        {
//            case ProjectSettingsManager.AnchorMode.Spatial:
//#if UNITY_WSA
//                AzureSpatialAnchorManager.Instance.InitializeStartAnchoring();
//#endif
//                break;

//            case ProjectSettingsManager.AnchorMode.QRCode:
//                QRCodesManager.Instance.StartQRTracking();
//                break;

//            case ProjectSettingsManager.AnchorMode.Object:
//                AzureObjectAnchorManager.Instance.StartSearching();
//                break;

//            case ProjectSettingsManager.AnchorMode.Image:
//                //TODO: Vuforia
//                break;
//        }
//    }

//    public void ServerSkipAnchor()
//    {
//        GameObject serverAnchorLocation = new GameObject("ServerAnchor");
//        serverAnchorLocation.transform.position = Vector3.forward;

//        switch (ProjectSettingsManager.Instance.anchorMode)
//        {
//            case ProjectSettingsManager.AnchorMode.QRCode:
//                QRCodesManager.Instance.qrRotationOffset = Vector3.zero;
//                AnchorContentController.Instance.ShowContent(serverAnchorLocation.transform);
//                InstructionManager.Instance.DisableInstructionPanel();

//                StartCoroutine(QRCodeLockDelay());
//                break;

//            case ProjectSettingsManager.AnchorMode.Object:
//                Debug.Log("TODO");
//                break;

//            case ProjectSettingsManager.AnchorMode.Image:
//                Debug.Log("TODO");
//                break;
//        }
//    }

//    public void SetAllPlayersTransformToContent()
//    {
//        //Sync and show player's crystal across multiplayer by setting their parent as the ContentContainer
//        FishNetPlayer[] allPlayers = FindObjectsOfType<FishNetPlayer>();

//        foreach (FishNetPlayer player in allPlayers)
//        {
//            player.UpdatePlayerVisualState(true);
//            player.transform.parent = AnchorContentController.Instance.containerGameObject.transform;
//        }
//    }

//    public void SetAllPlayersTransformToContent(Transform _transform)
//    {
//        //Sync and show player's crystal across multiplayer by setting their parent as the ContentContainer
//        FishNetPlayer[] allPlayers = FindObjectsOfType<FishNetPlayer>();
//        foreach (FishNetPlayer player in allPlayers)
//        {
//            player.UpdatePlayerVisualState(true);
//            player.transform.parent = _transform;
//        }
//    }

//    #region QR Code Logic
//    /// <summary>
//    /// Simple logic to check recognized QR Code's string and compare with ProjectConfiguration's qrCodeToLookout string to trigger successful anchor
//    /// </summary>

//    public void CompareQRCode(Microsoft.MixedReality.QR.QRCode _qrCode, Transform _transform)
//    {
//        int diff = DateTimeOffset.Compare(_qrCode.LastDetectedTime, startTime);
//        if (!qrLock) {
//            if (diff >= 0)
//            {
//                if (_qrCode.Data == ProjectSettingsManager.Instance.qrCodeToLookout)
//                {
//                    Debug.Log("Anchor QR Code found!, updating ContentContainer now");
//                    AnchorContentController.Instance.ShowContent(_transform);

//                    InstructionManager.Instance.DisableInstructionPanel();
//                    StartCoroutine(QRCodeLockDelay()); //A short delay to allow the Unity GameObject to set it's transform to the Physical QR Code location before disabling/enabling continous tracking
//                }
//            }
//        }
//    }

//    public IEnumerator QRCodeLockDelay()
//    {
//        yield return new WaitForSeconds(1f);

//        qrLock = !ProjectSettingsManager.Instance.continuousTracking;

//        if (!ProjectSettingsManager.Instance.continuousTracking)
//            QRCodesManager.Instance.StopQRTracking();

//        SetAllPlayersTransformToContent();
//    }

//    public void RescanQRCode()
//    {
//        QRCode[] cachedQRCodeGameObjects = FindObjectsOfType<QRCode>();

//        for (int i = 0; i < cachedQRCodeGameObjects.Length; i++)
//            Destroy(cachedQRCodeGameObjects[i].gameObject);

//        qrLock = false;
//        startTime = DateTime.Now;

//        ProjectSettingsManager.Instance.handMenu.SetActive(false);
//        AnchorContentController.Instance.HideContent();
//        InstructionManager.Instance.ShowInstructionPanel("ScanQR");
//    }
//#endregion

//#region Object Anchor Logic
//    /// <summary>
//    /// Simple logic to check recognized Object Anchor Model ID and compare with ProjectConfiguration's objectAnchorIdToLookout string to trigger successful anchor
//    /// </summary>
//    GameObject objectAnchorFoundPrefab;
//    public void CompareModelId(TrackedObjectData _trackedObjectState, Transform _transform)
//    {
//        if (_trackedObjectState.ModelFileName == ProjectSettingsManager.Instance.objectAnchorIdToLookout && _trackedObjectState.SurfaceCoverage >= AzureObjectAnchorManager.Instance.coverageAcceptanceValue) 
//        {
//            Debug.Log("Object Anchor found with coverage value of " + _trackedObjectState.SurfaceCoverage + ", updating ContentContainer now");
//            //Spawns a ObjectAnchorFoundPrefab on transform and play Found animation
//            if (objectAnchorFoundPrefab == null)
//            {
//                objectAnchorFoundPrefab = Instantiate(AzureObjectAnchorManager.Instance.objectAnchorFoundPrefab);
//                objectAnchorFoundPrefab.GetComponent<MeshFilter>().mesh = _trackedObjectState.ModelMesh;
//                objectAnchorFoundPrefab.transform.localPosition = _transform.position;
//                objectAnchorFoundPrefab.transform.rotation = _transform.rotation;
//                objectAnchorFoundPrefab.GetComponent<Animator>().SetTrigger("Found");
//            }

//            AnchorContentController.Instance.ShowContent(_transform);
//            AzureObjectAnchorManager.Instance.StopSearching();
//            InstructionManager.Instance.DisableInstructionPanel();
//            SetAllPlayersTransformToContent();
//        }
//    }
//#endregion

//#region Testing Anchoring within Unity Editor
//#if UNITY_EDITOR
//    private GameObject mockQRCode = null;
//    private GameObject mockObjectAnchor = null;

//    private void Update()
//    {
//        //Testing in UnityEditor to trigger anchor events if you do not have a HoloLens 2
//        if (Input.GetKeyUp(KeyCode.F))
//        {
//            if (ProjectSettingsManager.Instance.anchorMode == ProjectSettingsManager.AnchorMode.QRCode)
//            {
//                if (mockQRCode == null)
//                    mockQRCode = new GameObject("MockQRCode");

//                mockQRCode.transform.position = Vector3.forward;

//                Debug.Log("Unity Editor detected, going to place mock QR Code");
//                QRCodesManager.Instance.qrRotationOffset = Vector3.zero;
//                AnchorContentController.Instance.ShowContent(mockQRCode.transform);
//                InstructionManager.Instance.DisableInstructionPanel();
//                StartCoroutine(QRCodeLockDelay());
//            }
//            else if (ProjectSettingsManager.Instance.anchorMode == ProjectSettingsManager.AnchorMode.Object)
//            {
//                Debug.Log("Unity Editor detected, simulating on successful object recognition");

//                if (mockObjectAnchor == null)
//                    mockObjectAnchor = new GameObject("MockObject");

//                mockObjectAnchor.transform.position = Vector3.forward;

//                AnchorContentController.Instance.ShowContent(mockObjectAnchor.transform);
//                InstructionManager.Instance.DisableInstructionPanel();

//                SetAllPlayersTransformToContent();
//            }
//            else if (ProjectSettingsManager.Instance.anchorMode == ProjectSettingsManager.AnchorMode.Image)
//            {
//                Debug.Log("Insert Editor Mock ImageAnchor logic here");
//            }
//        }
//    }
//#endif
//#endregion
//}