using UnityEngine;
using TMPro;
using UnityEngine.UI;
using FishNet;
using System.Net;
using System.Linq;

public class DebugWindowServer : MonoBehaviour
{
    #region Singleton Declaration
    private static DebugWindowServer _Instance;
    public static DebugWindowServer Instance
    {
        get
        {
            if (!_Instance)
                _Instance = FindObjectOfType<DebugWindowServer>();

            return _Instance;
        }
    }

    #endregion
    public bool showOnStart = false;
    public TextMeshProUGUI appVersionText;
    public GameObject debugItems;
    public TextMeshProUGUI debugText = default;
    public TextMeshProUGUI framerateText;
    public TextMeshProUGUI ipAddressPortText;
    [SerializeField] private ScrollRect scrollRect;

    #region Framerate
    const float fpsMeasurePeriod = 0.5f;
    private int m_FpsAccumulator = 0;
    private float m_FpsNextPeriod = 0;
    private int m_CurrentFps;
    const string display = "{0} fps";
    #endregion

    private void Start()
    {
        // Subscribe to log message events
        Application.logMessageReceived += HandleLog;

        appVersionText.text = "v" + Application.version;

        if (showOnStart)
            ToggleServerDebugPanel(true);

        string connection = "IP Address: " + GetLocalIPv4()
            + "\nTransport Port: " + InstanceFinder.TransportManager.Transport.GetPort()
            + "\nAdvertising Port: " + (((int)InstanceFinder.TransportManager.Transport.GetPort()) + 100);
        ipAddressPortText.text = connection;
    }

    private void OnDestroy()
    {
        Application.logMessageReceived -= HandleLog;
    }

    public void ToggleServerDebugPanel(bool _state)
    {
        debugItems.SetActive(_state);
    }

    private void HandleLog(string message, string stackTrace, LogType type)
    {
        debugText.text += "• " + message + " \n";
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.BackQuote))
        {
            ToggleServerDebugPanel(!debugItems.activeSelf); 
        }

            #region Framerate
        // Measure average frames per second
        m_FpsAccumulator++;

        if (Time.realtimeSinceStartup > m_FpsNextPeriod)
        {
            m_CurrentFps = (int)(m_FpsAccumulator / fpsMeasurePeriod);
            m_FpsAccumulator = 0;
            m_FpsNextPeriod += fpsMeasurePeriod;
            framerateText.text = (string.Format(display, m_CurrentFps));
        }
        #endregion
    }

    public string GetLocalIPv4()
    {
        return Dns.GetHostEntry(Dns.GetHostName())
            .AddressList.First(
                f => f.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            .ToString();
    }
}
