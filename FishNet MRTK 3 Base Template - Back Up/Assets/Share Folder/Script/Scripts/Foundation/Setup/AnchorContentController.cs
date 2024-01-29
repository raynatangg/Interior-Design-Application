//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class AnchorContentController : MonoBehaviour
//{
//    #region Singleton Declaration
//    private static AnchorContentController _Instance;
//    public static AnchorContentController Instance
//    {
//        get
//        {
//            if (!_Instance)
//                _Instance = FindObjectOfType<AnchorContentController>();

//            return _Instance;
//        }
//    }
//    #endregion

//    /// <summary>
//    /// This script controls the active state of the Content Container that is locked in the anchor's location
//    /// All anchored game objects should go under the container
//    /// </summary>

//    [SerializeField] AudioClip onRoomEnterAudio;
//    public GameObject containerGameObject;

//    [HideInInspector] public GameObject onboarding;

//    private Vector3 outOfFramePosition = new Vector3 (0, 99, 0);
//    [HideInInspector]public Vector3 originalPosition;

//    private void Awake()
//    {
//        if (_Instance == null)
//            _Instance = this;
//        else
//            Destroy(this.gameObject);

//        //Saves original ContentContainer position for later reference
//        originalPosition = containerGameObject.transform.position;
//        HideContent();
//    }

//    public void ShowContent(Transform _anchorLocation)
//    {
//        containerGameObject.transform.localPosition = _anchorLocation.position;
//        containerGameObject.transform.rotation = _anchorLocation.rotation;

//        //Adjusts ContentContainer's rotation from relevant offset values
//        if (ProjectSettingsManager.Instance.anchorMode == ProjectSettingsManager.AnchorMode.QRCode)
//        {
//            containerGameObject.transform.Rotate(QRCodesManager.Instance.qrRotationOffset, Space.Self);
//        }
//        else if (ProjectSettingsManager.Instance.anchorMode == ProjectSettingsManager.AnchorMode.Object)
//        {
//#if !UNITY_EDITOR
//            containerGameObject.transform.Translate(AzureObjectAnchorManager.Instance.objectAnchorPositionOffset, Space.Self);
//            containerGameObject.transform.Rotate(AzureObjectAnchorManager.Instance.objectAnchorRotationOffset, Space.Self);         
//#endif
//        }

//#if UNITY_WSA
//        ProjectSettingsManager.Instance.handMenu.SetActive(true);
//#endif
//    }

//    public void ShowContent()
//    {
//        /// <summary>
//        /// Instead of disabling the container gameobject to show/hide, we position the container to out of frame
//        /// This is because some scripts are still being referenced, especially Photon Network related
//        /// <summary>
//        containerGameObject.transform.localPosition = originalPosition;

//#if UNITY_WSA
//        if (LobbyManager.Instance.gameObject.activeSelf)
//            LobbyManager.Instance.gameObject.SetActive(false);

//        ProjectSettingsManager.Instance.handMenu.SetActive(true);
//        AudioManager.Instance.PlayOneshot(AudioManager.AudioType.SoundEffect, onRoomEnterAudio);
//#endif
//    }

//    public void HideContent()
//    {
//        containerGameObject.transform.localPosition = outOfFramePosition;
//    }
//}
