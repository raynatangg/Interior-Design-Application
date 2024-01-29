//// Copyright (c) Microsoft Corporation. All rights reserved.
//// Licensed under the MIT license.
//using System;

//using System.Threading.Tasks;
//using UnityEngine;
//using Microsoft.MixedReality.Toolkit;
//using System.Threading;
//using Microsoft.MixedReality.Toolkit.Input;
//using Microsoft.Azure.ObjectAnchors.Unity;

//public class TrackableObjectSearch : MonoBehaviour, IMixedRealityPointerHandler
//{
//    [Tooltip("The area to perform search")]
//    public GameObject SearchAreaCollider;

//    private IObjectAnchorsService _objectAnchorsService;

//    private ObjectAnchorManager _objactAnchorManager;
//    private SearchAreaController _searchAreaControl;

//    private ManualResetEvent _initialized;
//    #region Public methods

//    public void EnableAccuracyTrackingMode(bool enabled)
//    {
//        _objactAnchorManager.TrackingStrategy = enabled ?
//            ObjectAnchorManager.TrackingModeStrategy.Accurate :
//            ObjectAnchorManager.TrackingModeStrategy.Coarse;
//    }
//    #endregion

//    #region Unity script behavior

//    private void Awake()
//    {
//        _initialized = new ManualResetEvent(false);
//        _objectAnchorsService = ObjectAnchorsService.GetService();
//        Debug.Assert(_objectAnchorsService != null);
//    }

//    private async void Start()
//    {
//        //
//        // Wait for Mixed Reality system to be initialized.
//        //
//        await MixedRealityToolkitReady();

//        //
//        // Cache the object tracker
//        //
//        _objactAnchorManager = ObjectAnchorManager.Instance;
//        _objactAnchorManager.ActiveDetectionStrategy = ObjectAnchorManager.DetectionStrategy.Manual;
//        _objactAnchorManager.TrackingStrategy = ObjectAnchorManager.TrackingModeStrategy.Coarse;

//        _searchAreaControl = SearchAreaCollider.GetComponent<SearchAreaController>();

//        SearchAreaCollider.SetActive(true);

//        //
//        // Register input callback
//        //
//        CoreServices.InputSystem?.PushFallbackInputHandler(gameObject);

//        _initialized.Set();
//    }

//    private void OnDestroy()
//    {
//        CoreServices.InputSystem?.PopFallbackInputHandler();
//        //SearchAreaBoundingBox.SetActive(false);
//    }

//    private void Update()
//    {
//        if (!_initialized.WaitOne(0))
//        {
//            return;
//        }

//        if (_objectAnchorsService.Status == ObjectAnchorsServiceStatus.Paused)
//        {
//            // Remove all existing objects if not searching.
//            foreach (var instance in _objectAnchorsService.TrackingResults)
//            {
//                _objectAnchorsService.RemoveObjectInstance(instance.InstanceId);
//            }
//        }
//    }

//    #endregion

//    #region IMixedRealityPointerHandler interfaces

//    void IMixedRealityPointerHandler.OnPointerUp(MixedRealityPointerEventData eventData)
//    {
//        if (!_searchAreaControl.SearchAreaLocked && !eventData.used)
//        {
//            _searchAreaControl.PlaceSearchAreaBoundingBoxInFrontOfUser();
//            eventData.Use();
//        }
//    }

//    void IMixedRealityPointerHandler.OnPointerDown(MixedRealityPointerEventData eventData)
//    {
//    }

//    void IMixedRealityPointerHandler.OnPointerDragged(MixedRealityPointerEventData eventData)
//    {
//    }

//    void IMixedRealityPointerHandler.OnPointerClicked(MixedRealityPointerEventData eventData)
//    {
//    }
//    #endregion

//    #region Private methods


//    private Task MixedRealityToolkitReady()
//    {
//        return Task.Run(async () =>
//        {
//            while (!MixedRealityToolkit.IsInitialized)
//            {
//                await Task.Delay(500);
//            }
//        });
//    }
//    #endregion
//}