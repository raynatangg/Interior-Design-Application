//using Microsoft.Azure.ObjectAnchors.Unity;
//using UnityEngine;
////using Microsoft.Azure.ObjectAnchors.Unity.Sample;
////using Microsoft.Azure.ObjectAnchors.Unity;

//public class AzureObjectAnchorManager : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static AzureObjectAnchorManager _instance;

//    public static AzureObjectAnchorManager Instance
//    {
//        get
//        {
//            if (_instance == null)
//            {
//                _instance = FindObjectOfType<AzureObjectAnchorManager>();
//            }

//            return _instance;
//        }
//    }
//    #endregion
    
//    ObjectAnchorManager objectAnchorManager;
//    SpatialMappingController spatialMappingController;

//#if UNITY_EDITOR
//    [Help("The fields below belongs to Azure Object Anchoring set up options, the documentation provided by Microsoft does not exactly explain what some of them affects, adjust at your own risk if necessary!", UnityEditor.MessageType.Info)]
//#endif
//    [Header("Azure Object Anchor Configurations")]
//    [Tooltip("Auto = Objects will attempt to be be detected in the area around the user and will stop once an object has been found. \nManual = Detection needs to be requested")]
//    public ObjectAnchorManager.DetectionStrategy activeDetectionStrategy = ObjectAnchorManager.DetectionStrategy.Auto;
//    [Tooltip("Ambient = Device's already scanned environment data cache. \nActive =  Use fresh scan to prevent issue with stale data")]
//    public Microsoft.Azure.ObjectAnchors.ObjectObservationMode observationMode = Microsoft.Azure.ObjectAnchors.ObjectObservationMode.Ambient;
//    [Tooltip("TrackingStrategy defines how a previously detected object will be updated")]
//    public ObjectAnchorManager.TrackingModeStrategy trackingStrategy = ObjectAnchorManager.TrackingModeStrategy.Auto;
    
//    [Tooltip("Whether to show environment observations during object search")]
//    public bool showEnvironmentObservations = false;
//    [Tooltip("Whether to use multi-anchor placement for detected object instances")]
//    public bool multiAnchorPlacement = true;
//    [Tooltip("Whether to use single-anchor placement for detected object instances")]
//    public bool singleAnchorPlacement = false;
//    [Tooltip("Whether to scale rendering of the single-anchor placement for detected object instances")]
//    public bool scaleSingleAnchorPlacement = false;
//    [Tooltip("")]
//    public float maxScaleChange = 0.1f;
//    [Tooltip("")]
//    public float allowedVerticalOrientationInDegrees = 0f;
//    [Tooltip("Lower to better detect objects that are challenging for the HoloLens to detect. \nHigher values will reduce the frequency of false detections.")]
//    public float coverageThresholdFactor = 1.0f;

//    [Space(10)]

//    [Header("On Anchor Found Configurations")]
//    [Tooltip("Different object geometry and environment will affect a detected object's coverage, this value used to measure and accept detected objects")]
//    public float coverageAcceptanceValue = .75f;
//    [Tooltip("Offset of the position of ContentContainer transform from found object's LogicalCenter transform")]
//#if UNITY_EDITOR
//    [Help("If the Anchor Mode is Object, the two Vector3 below determines the rotation/position offset of the ContentContainer.", UnityEditor.MessageType.Info)]
//#endif
//    public Vector3 objectAnchorPositionOffset;
//    [Tooltip("Offset of the rotation of ContentContainer transform from found object's LogicalCenter transform")]
//    public Vector3 objectAnchorRotationOffset;
//    public GameObject objectAnchorFoundPrefab;

//    private void Awake()
//    {
//        objectAnchorManager = GetComponent<ObjectAnchorManager>();
//        spatialMappingController = GetComponent<SpatialMappingController>();
//    }

//    public void StartSearching()
//    {
//        objectAnchorManager.ActiveDetectionStrategy = activeDetectionStrategy;
//        objectAnchorManager.ObservationMode = observationMode;
//        objectAnchorManager.TrackingStrategy = trackingStrategy;
//        objectAnchorManager.ShowEnvironmentObservations = showEnvironmentObservations;
//        objectAnchorManager.MultiAnchorPlacement = multiAnchorPlacement;
//        objectAnchorManager.SingleAnchorPlacement = singleAnchorPlacement;
//        objectAnchorManager.MaxScaleChange = maxScaleChange;
//        objectAnchorManager.AllowedVerticalOrientationInDegrees = allowedVerticalOrientationInDegrees;
//        objectAnchorManager.CoverageThresholdFactor = coverageThresholdFactor;

//        spatialMappingController.StartObserver();
//        Debug.Log("Starting Object Anchor Search!");
//        ObjectAnchorsService.GetService().Resume();        
//    }

//    public void StopSearching()
//    {
//        spatialMappingController.StopObserver();
//        ObjectAnchorsService.GetService().Pause();
//    }
//}