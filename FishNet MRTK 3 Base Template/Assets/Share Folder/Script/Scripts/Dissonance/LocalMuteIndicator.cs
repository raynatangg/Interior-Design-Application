//using Dissonance;
//using Microsoft.MixedReality.Toolkit.UI;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class LocalMuteIndicator : MonoBehaviour
//{
//    [SerializeField] private GameObject muteIndicator;
//    [SerializeField] private float volumeThresholdConsideredToBeSpeaking = 0.01f;

//    private bool dissonanceInitialised = false;
//    private bool muteIndicatorShown = false;
//    private bool startMuteCheck = false;

//    public bool StartMuteCheck
//    {
//        get { return startMuteCheck; }
//        set
//        {
//            startMuteCheck = value;
//            if (!value)
//                HideMuteIndicator();
//        }
//    }

//    public static LocalMuteIndicator Instance = null;

//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;
//        else
//            Destroy(Instance);
//    }

//    private void Start()
//    {
//        StartCoroutine(SubscribeToDissonanceReferences());
//    }

//    private IEnumerator SubscribeToDissonanceReferences()
//    {
//        yield return new WaitUntil(() => DissonanceReferences.Instance != null);
//        DissonanceReferences.Instance.OnReferencesUpdatedAction += InitialiseLocalMuteIndicator;
//    }

//    private void Update()
//    {
//        if (!dissonanceInitialised || !StartMuteCheck)
//            return;

//        if ((DissonanceReferences.Instance == null) || (DissonanceReferences.Instance.VoicePlayerState == null))
//            return;

//        if (DissonanceReferences.Instance.VoicePlayerState.IsSpeaking && !muteIndicatorShown)
//        {
//            if (DissonanceReferences.Instance.VoicePlayerState.Amplitude >= volumeThresholdConsideredToBeSpeaking)
//                ShowMuteIndicator();
//        }
//        else if (!DissonanceReferences.Instance.VoicePlayerState.IsSpeaking && muteIndicatorShown)
//        {
//            if (DissonanceReferences.Instance.VoicePlayerState.Amplitude < volumeThresholdConsideredToBeSpeaking)
//                HideMuteIndicator();
//        }
//    }

//    private void InitialiseLocalMuteIndicator()
//    {
//        dissonanceInitialised = true;
//    }

//    private void ShowMuteIndicator()
//    {
//        muteIndicatorShown = true;
//        muteIndicator.SetActive(true);
//    }

//    private void HideMuteIndicator()
//    {
//        muteIndicatorShown = false;
//        muteIndicator.SetActive(false);
//    }
//}
