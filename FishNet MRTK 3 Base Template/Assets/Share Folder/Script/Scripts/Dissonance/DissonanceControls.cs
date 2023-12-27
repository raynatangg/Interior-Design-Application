//using Dissonance;
//using Dissonance.Integrations.FishNet;
////using Microsoft.MixedReality.Toolkit.UI;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using TMPro;
//using System;
//using MixedReality.Toolkit.UX;

//public class DissonanceControls : MonoBehaviour {
//    [Header("Default Values")]
//    [SerializeField] private float defaultVolume = 0.5f;
//    [SerializeField] private float defaultRemoteVolume = 0.5f;

//    [Header("Mic Volume Slider References")]
//    [SerializeField] private Slider micVolumeSliderObject;
//    [SerializeField] private TextMeshPro micVolumeSliderValueText;

//    [Header("Remote Volume Slider References")]
//    [SerializeField] private Slider remoteVolumeSliderObject;
//    [SerializeField] private TextMeshPro remoteVolumeSliderValueText;

//    private bool defaultMuteToggle = false;

//    private void Awake() {
//        //micVolumeSliderObject.OnValueUpdated.AddListener(OnVolumeSliderUpdated);
//        //remoteVolumeSliderObject.OnValueUpdated.AddListener(OnRemoteVolumeSliderUpdated);
//    }

//    //private void Update()
//    //{
//    //    Debug.Log($"Current Mic Output Volume: {DissonanceReferences.Instance.VoicePlayerState.Amplitude}");
//    //}

//    public void SetupInitialValues() {
//        DissonanceReferences.Instance.DissonanceComms.IsMuted = defaultMuteToggle;
//        micVolumeSliderObject.Value = defaultVolume;
//        remoteVolumeSliderObject.Value = defaultRemoteVolume;
//    }


//    public void ToggleMute(bool isMuted) {
//        DissonanceReferences.Instance.DissonanceComms.IsMuted = isMuted;
//    }

//    public void OnVolumeSliderUpdated(SliderEventData e) {
//        SetFaderVolumes(e.NewValue);
//    }

//    public void SetFaderVolumes(float volume) {
//        if (DissonanceReferences.Instance == null || DissonanceReferences.Instance.VoiceBroadcastTrigger == null)
//            return;

//        volume = (float)Math.Round(volume, 2);

//        DissonanceReferences.Instance.VoiceBroadcastTrigger.ActivationFader.Volume = volume;
//        DissonanceReferences.Instance.VoiceBroadcastTrigger.ColliderTriggerFader.Volume = volume;

//        micVolumeSliderValueText.text = volume.ToString("0.00");
//    }

//    public void OnRemoteVolumeSliderUpdated(SliderEventData e) {
//        SetRemoteVoiceVolume(e.NewValue);
//    }

//    public void SetRemoteVoiceVolume(float volume) {
//        if (DissonanceReferences.Instance == null || DissonanceReferences.Instance.DissonanceComms == null)
//            return;

//        DissonanceReferences.Instance.DissonanceComms.RemoteVoiceVolume = volume;

//        remoteVolumeSliderValueText.text = volume.ToString("0.00");
//    }
//}
