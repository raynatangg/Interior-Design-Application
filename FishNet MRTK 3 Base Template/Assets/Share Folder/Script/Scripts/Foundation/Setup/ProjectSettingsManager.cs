//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class ProjectSettingsManager : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static ProjectSettingsManager _Instance;
//    public static ProjectSettingsManager Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<ProjectSettingsManager>();

//            return _Instance;
//        }
//    }
//    #endregion

//    /// <summary>
//    /// This script configures the whole application to your project scope
//    /// </summary>

//    //[Header("Experience Type")]
//    public ExperienceType experienceType;
//    [Header("General Setup")]
//    [SerializeField] private GameObject networkLobby;
//    [SerializeField] private GameObject mainSceneLoader;
//    public GameObject handMenu;

//    [Header("Anchor Mode")]
//    public AnchorMode anchorMode;
//    [Tooltip("String to authenticate and set as reference, for Template it will be 'KLDC' with reference image in Sprites/Others folder")]
//    public string qrCodeToLookout = "KLDC";
//    [Tooltip("Enable if you want the application to continuously refresh the content to match the QR Code's physical location, else the content will only match upon registration")]
//    public bool continuousTracking;
//    [Tooltip("The string of your uploaded Azure Object Anchor id, used for the system to trigger successful anchor")]
//    public string objectAnchorIdToLookout;

//    [Header("Lobby System")]
//    public bool hasLobbySystem;
//    public GameObject lobbyManagerPrefab;

//    [Header("Dissonance")]
//    public bool hasDissonance;
//    [SerializeField] private NetworkSceneTransition networkSceneTransition;

//    public enum ExperienceType
//    {
//        Singleplayer,
//        Multiplayer
//    }

//    public enum AnchorMode
//    {
//        None,
//        Spatial,
//        QRCode,
//        Object,
//        Image
//    }

//    private void Start()
//    {
//#if UNITY_WSA
//        StartLobbySystem(hasLobbySystem);
//        networkSceneTransition.enabled = hasDissonance;
//#endif
//    }

//    public void StartExperience()
//    {
//        if (experienceType == ExperienceType.Multiplayer)
//        {
//            networkLobby.gameObject.SetActive(true);
//        }

//        if (!hasDissonance)
//            mainSceneLoader.SetActive(true);
//    }    

//    public void StartLobbySystem(bool allowMultipleSession)
//    {
//        if (LobbyManager.Instance == null)
//            LobbyManager.Instance = Instantiate(lobbyManagerPrefab).GetComponent<LobbyManager>();

//        LobbyManager.Instance.InitializeLobbyManager(allowMultipleSession);
//    }
//}
