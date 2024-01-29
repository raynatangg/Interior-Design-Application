//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using FishNet;
//using FishNet.Transporting;

//public class InstructionManager : Singleton<InstructionManager>
//{
//    /// <summary>
//    /// This script is responsible for calling the InstructionManager panel to show instructions during set-up
//    /// For example, "Please scan QR Code" or "Please place spatial anchor"
//    /// </summary>

//    [Header("General Containers")]
//    public GameObject panelContainer;
//    public GameObject instructionsContainer;
//    public GameObject appDetailsContainer;

//    [Header("Individual Instruction Panel")]
//    public GameObject scanQR;
//    public GameObject scanSpace;
//    public GameObject placeSpatialAnchor;
//    public GameObject waitForSpatialAnchor;
//    public GameObject matchSpace;
//    public GameObject spaceMatched;
//    public GameObject scanObject;
//    public GameObject connectionLost;

//    [Header("Sound Effect")]
//    [SerializeField] private AudioClip onCompleteSfx;


//    private void Awake()
//    {
//        appDetailsContainer.SetActive(false);
//        DisableInstructionPanel();

//        //Subscribes to SceneLoad by Unity's SceneManager
//        SceneManager.sceneLoaded += OnSceneLoaded;

//#if UNITY_WSA
//        InstanceFinder.TransportManager.Transport.OnClientConnectionState += OnConnectionStopped;
//#endif
//    }

//    public void ShowInstructionPanel(string _panel)
//    {
//        if (!panelContainer.activeSelf)
//            panelContainer.SetActive(true);

//        GameObject panelToShow = null;

//        switch (_panel)
//        {
//            case "ScanQR":
//                panelToShow = scanQR;
//                break;

//            case "ScanSpace":
//                panelToShow = scanSpace;
//                break;

//            case "PlaceSpatialAnchor":
//                panelToShow = placeSpatialAnchor;
//                break;

//            case "WaitForSpatialAnchor":
//                panelToShow = waitForSpatialAnchor;
//                break;

//            case "MatchSpace":
//                panelToShow = matchSpace;
//                break;

//            case "SpaceMatched":
//                panelToShow = spaceMatched;
//                StartCoroutine(DisableInstructionPanelDelay(2f));
//                break;

//            case "ScanObject":
//                panelToShow = scanObject;
//                StartCoroutine(DisableInstructionPanelDelay(5f));
//                break;

//            case "ConnectionLost":
//                panelToShow = connectionLost;
//                break;
//        }

//        foreach (Transform instructions in instructionsContainer.transform)
//        {
//            if (instructions == panelToShow.transform)
//                instructions.gameObject.SetActive(true);
//            else
//                instructions.gameObject.SetActive(false);
//        }
//    }

//    public void DisableInstructionPanel()
//    {
//        foreach (Transform instructions in instructionsContainer.transform)
//        {
//            instructions.gameObject.SetActive(false);
//        }

//        if (panelContainer.activeSelf)
//            panelContainer.SetActive(false);
//    }

//    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//    {
//        //Does not trigger on ConfigurationScene
//        if (scene.buildIndex != 0)
//        {
//            //Disable application details panel
//            if (appDetailsContainer.activeSelf)
//                appDetailsContainer.SetActive(false);

//            #region Console Log purpose
//            string experienceType;
//            string anchorMode = "";
//            #endregion
//            string panelToShow = "";

//            if (ProjectSettingsManager.Instance.experienceType == ProjectSettingsManager.ExperienceType.Singleplayer)
//            {
//                //SinglePlayer
//                experienceType = "Single Player";

//                switch (ProjectSettingsManager.Instance.anchorMode)
//                {
//                    case ProjectSettingsManager.AnchorMode.None:
//                        anchorMode = "None";

//                        //Since no anchor system is selected, show content directly from device's current location
//                        AnchorContentController.Instance.ShowContent();
//                        break;

//                    case ProjectSettingsManager.AnchorMode.Spatial:
//                        anchorMode = "Spatial";
//                        panelToShow = "PlaceSpatialAnchor";
//                        break;

//                    case ProjectSettingsManager.AnchorMode.QRCode:
//                        anchorMode = "QR Code";
//                        panelToShow = "ScanQR";
//                        break;

//                    case ProjectSettingsManager.AnchorMode.Object:
//                        anchorMode = "Object";

//                        panelToShow = "ScanObject";
//                        break;
//                }
//            }
//            else
//            {
//                //MultiPlayer
//                experienceType = "Multi-Player";

//                switch (ProjectSettingsManager.Instance.anchorMode)
//                {
//                    case ProjectSettingsManager.AnchorMode.None:
//                        anchorMode = "None";

//                        //Since no anchor system is selected, show content directly from device's current location
//                        AnchorContentController.Instance.ShowContent();
//                        break;

//                    case ProjectSettingsManager.AnchorMode.Spatial:
//                        anchorMode = "Spatial";
//                        break;

//                    case ProjectSettingsManager.AnchorMode.QRCode:
//                        anchorMode = "QR Code";
//                        panelToShow = "ScanQR";
//                        break;

//                    case ProjectSettingsManager.AnchorMode.Object:
//                        anchorMode = "Object";

//                        panelToShow = "ScanObject";
//                        break;
//                }
//            }

//            if (panelToShow != "")
//                ShowInstructionPanel(panelToShow);

//#if UNITY_WSA
//            //Start configured anchor mode via the AnchorManagersController.cs

//            /// <summary>
//            /// The code below has been updated to be called via OnEnableEvents Component under ConfigurationScene > InstructionsManager > PanelContainer
//            /// Because for some reason on joining FishNet sessions, something is not allowing specific actions to run but the above mentioned way still runs fine.
//            /// </summary>

//            //AnchorManagersController.Instance.EnableStartAnchoring();
//#endif
//#if UNITY_STANDALONE_WIN
//            //Server will skip anchoring and automatically place anchor infront of default camera view
//            AnchorManagersController.Instance.ServerSkipAnchor();
//#endif
//            Debug.LogFormat("{0} application has started! Anchoring mode: {1}.", experienceType, anchorMode);
//        }
//    }

//    IEnumerator DisableInstructionPanelDelay(float _delay)
//    {
//        yield return new WaitForSeconds(_delay);

//        DisableInstructionPanel();
//    }

//    public void PlayOnSuccessfulAnchor()
//    {
//        AudioManager.Instance.PlayOneshot(AudioManager.AudioType.SoundEffect, onCompleteSfx);
//    }

//    public void OnConnectionStopped(ClientConnectionStateArgs args)
//    {
//        if (args.ConnectionState == LocalConnectionState.Stopped)
//        {
//            ShowInstructionPanel("ConnectionLost");
//        }
//    }
//}
