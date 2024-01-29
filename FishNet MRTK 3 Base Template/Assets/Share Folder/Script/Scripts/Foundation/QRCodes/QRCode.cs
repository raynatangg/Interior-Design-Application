//using Microsoft.MixedReality.Toolkit.Input;
//using UnityEngine;

//[RequireComponent(typeof(SpatialGraphNodeTracker))]
//public class QRCode : MonoBehaviour, IMixedRealityPointerHandler
//{
//    public Microsoft.MixedReality.QR.QRCode qrCode;
//    public float PhysicalSize { get; private set; }
//    public string CodeText { get; private set; }

//    public bool isDebug;

//    #region Debug Declarations
//    private GameObject qrCodeCube;
//    private GameObject debugItems;
//    private TextMesh QRID;
//    private TextMesh QRNodeID;
//    private TextMesh QRText;
//    private TextMesh QRVersion;
//    private TextMesh QRTimeStamp;
//    private TextMesh QRSize;
//    private GameObject QRInfo;
//    private bool validURI = false;
//    private bool launch = false;
//    private System.Uri uriResult;
//    private long lastTimeStamp = 0;
//    #endregion

//    void Start()
//    {
//        #region Debug
//        PhysicalSize = 0.1f;
//        CodeText = "Dummy";
//        if (qrCode == null)
//        {
//            throw new System.Exception("QR Code Empty");
//        }

//        PhysicalSize = qrCode.PhysicalSideLength;
//        CodeText = qrCode.Data;

//        debugItems = gameObject.transform.Find("DebugItems").gameObject;
//        qrCodeCube = debugItems.transform.Find("Cube").gameObject;
//        QRInfo = debugItems.transform.Find("QRInfo").gameObject;
//        QRID = QRInfo.transform.Find("QRID").gameObject.GetComponent<TextMesh>();
//        QRNodeID = QRInfo.transform.Find("QRNodeID").gameObject.GetComponent<TextMesh>();
//        QRText = QRInfo.transform.Find("QRText").gameObject.GetComponent<TextMesh>();
//        QRVersion = QRInfo.transform.Find("QRVersion").gameObject.GetComponent<TextMesh>();
//        QRTimeStamp = QRInfo.transform.Find("QRTimeStamp").gameObject.GetComponent<TextMesh>();
//        QRSize = QRInfo.transform.Find("QRSize").gameObject.GetComponent<TextMesh>();

//        QRID.text = "Id:" + qrCode.Id.ToString();
//        QRNodeID.text = "NodeId:" + qrCode.SpatialGraphNodeId.ToString();
//        QRText.text = CodeText;

//        if (System.Uri.TryCreate(CodeText, System.UriKind.Absolute, out uriResult))
//        {
//            validURI = true;
//            QRText.color = Color.blue;
//        }

//        QRVersion.text = "Ver: " + qrCode.Version;
//        QRSize.text = "Size:" + qrCode.PhysicalSideLength.ToString("F04") + "m";
//        QRTimeStamp.text = "Time:" + qrCode.LastDetectedTime.ToString("MM/dd/yyyy HH:mm:ss.fff");
//        QRTimeStamp.color = Color.yellow;
//        //Debug.Log("Id= " + qrCode.Id + "NodeId= " + qrCode.SpatialGraphNodeId + " PhysicalSize = " + PhysicalSize + " TimeStamp = " + qrCode.SystemRelativeLastDetectedTime.Ticks + " QRVersion = " + qrCode.Version + " QRData = " + CodeText);

//        debugItems.SetActive(isDebug ? true : false);
//        #endregion
//    }

//    void UpdatePropertiesDisplay()
//    {
//        #region Debug
//        // Update properties that change
//        if (qrCode != null && lastTimeStamp != qrCode.SystemRelativeLastDetectedTime.Ticks)
//        {
//            QRSize.text = "Size:" + qrCode.PhysicalSideLength.ToString("F04") + "m";

//            QRTimeStamp.text = "Time:" + qrCode.LastDetectedTime.ToString("MM/dd/yyyy HH:mm:ss.fff");
//            QRTimeStamp.color = QRTimeStamp.color == Color.yellow ? Color.white : Color.yellow;
//            PhysicalSize = qrCode.PhysicalSideLength;
//            //Debug.Log("Id= " + qrCode.Id + "NodeId= " + qrCode.SpatialGraphNodeId + " PhysicalSize = " + PhysicalSize + " TimeStamp = " + qrCode.SystemRelativeLastDetectedTime.Ticks + " Time = " + qrCode.LastDetectedTime.ToString("MM/dd/yyyy HH:mm:ss.fff"));

//            qrCodeCube.transform.localPosition = new Vector3(PhysicalSize / 2.0f, PhysicalSize / 2.0f, 0.0f);
//            qrCodeCube.transform.localScale = new Vector3(PhysicalSize, PhysicalSize, 0.005f);
//            lastTimeStamp = qrCode.SystemRelativeLastDetectedTime.Ticks;
//            QRInfo.transform.localScale = new Vector3(PhysicalSize / 0.2f, PhysicalSize / 0.2f, PhysicalSize / 0.2f);
//        }
//        #endregion
//    }

//    void Update()
//    {
//        if (isDebug)
//            UpdatePropertiesDisplay();

//        if (launch)
//        {
//            launch = false;
//            LaunchUri();
//        }

//        AnchorManagersController.Instance.CompareQRCode(qrCode, this.transform);
//    }

//    void LaunchUri()
//    {
//#if WINDOWS_UWP
//            // Launch the URI
//            UnityEngine.WSA.Launcher.LaunchUri(uriResult.ToString(), true);
//#endif
//    }

//    void IMixedRealityPointerHandler.OnPointerDown(MixedRealityPointerEventData eventData) { }

//    void IMixedRealityPointerHandler.OnPointerDragged(MixedRealityPointerEventData eventData) { }

//    void IMixedRealityPointerHandler.OnPointerUp(MixedRealityPointerEventData eventData) { }

//    void IMixedRealityPointerHandler.OnPointerClicked(MixedRealityPointerEventData eventData)
//    {
//        if (validURI)
//        {
//            launch = true;
//        }
//    }
//}
