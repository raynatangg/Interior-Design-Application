//using FishNet;
//using Microsoft.MixedReality.Toolkit.UI;
//using TMPro;
//using UnityEngine;
//using UnityEngine.UI;
//using FishNet.Component.Utility;
//using FishNet.Managing.Timing;
//using System;

//public class DebugWindowClient : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static DebugWindowClient _Instance;
//    public static DebugWindowClient Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<DebugWindowClient>();

//            return _Instance;
//        }
//    }
//    #endregion

//    public TextMeshProUGUI debugText = default;
//    public TextMeshProUGUI appVersionText;
//    public TextMeshProUGUI framerateText;
//    [SerializeField] private ScrollRect scrollRect;

//    public TextMeshProUGUI roomNumberText;
//    public TextMeshProUGUI roomPlayersText;
//    public TextMeshProUGUI pingText;

//    [SerializeField] private Interactable panelPinToggle;
//    [SerializeField] private FollowMeToggle followMeToggle;

//    #region Framerate
//    const float fpsMeasurePeriod = 0.5f;
//    private int m_FpsAccumulator = 0;
//    private float m_FpsNextPeriod = 0;
//    private int m_CurrentFps;
//    const string display = "{0} fps";
//    #endregion

//    private void Start()
//    {
//        // Subscribe to log message events
//        Application.logMessageReceived += HandleLog;

//        appVersionText.text = "v" + Application.version;

//        m_FpsNextPeriod = Time.realtimeSinceStartup + fpsMeasurePeriod;
//    }

//    private void OnDestroy()
//    {
//        Application.logMessageReceived -= HandleLog;
//    }

//    private void HandleLog(string message, string stackTrace, LogType type)
//    {
//        debugText.text += "• " + message + " \n";
//        Canvas.ForceUpdateCanvases();
//        scrollRect.verticalNormalizedPosition = 0;
//    }
        
//    private void Update()
//    {
//        #region Framerate
//        // Measure average frames per second
//        m_FpsAccumulator++;

//        if (Time.realtimeSinceStartup > m_FpsNextPeriod)
//        {
//            m_CurrentFps = (int)(m_FpsAccumulator / fpsMeasurePeriod);
//            m_FpsAccumulator = 0;
//            m_FpsNextPeriod += fpsMeasurePeriod;
//            framerateText.text = (string.Format(display, m_CurrentFps));
//        }
//        #endregion

//        if (gameObject.activeSelf)
//        {
//            /// <summary>
//            /// Only get ping when debug panel is active
//            /// Copied for FishNet's PingDisplay Class
//            /// </summary>

//            long ping;
//            TimeManager tm = InstanceFinder.TimeManager;
//            if (tm == null)
//            {
//                ping = 0;
//            }
//            else
//            {
//                ping = tm.RoundTripTime;
//                long deduction = 0;

//                deduction = (long)(tm.TickDelta * 1000d);
//                /* If host subtract two ticks, if client only subtract one tick.
//                * This will reflect the users real ping without the tick rate latency. */
//                if (InstanceFinder.IsHost)
//                    deduction *= 2;

//                ping = (long)Mathf.Max(0, ping - deduction);
//            }

//            pingText.text = ping + "ms";
//        }
//    }

//    public void ShowPanel()
//    {
//        panelPinToggle.IsToggled = false;
//        followMeToggle.SetFollowMeBehavior(true);

//         UpdateValues();
//    }

//    public void UpdateValues()
//    {
//        try
//        {
//            roomNumberText.text = "Room " + ((InstanceFinder.TransportManager.Transport.GetPort() - 7770) + 1);
//            roomPlayersText.text = (FindObjectsOfType<FishNetPlayer>().Length - 1).ToString();
//        }
//        catch (Exception e)
//        {

//        }
//    }
//}