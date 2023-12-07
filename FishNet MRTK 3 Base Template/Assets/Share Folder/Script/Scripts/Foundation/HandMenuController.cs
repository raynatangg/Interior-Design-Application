//using Microsoft.MixedReality.Toolkit.UI;
//using Microsoft.MixedReality.Toolkit.Utilities.Solvers;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;

//public class HandMenuController : Singleton<HandMenuController>
//{
//    [Header("Toggles")]
//    [SerializeField] Interactable selectToggle;
//    public Interactable SelectToggle {get { return selectToggle; }}
//    [SerializeField] Interactable libraryToggle;
//    [SerializeField] Interactable drawToggle;
//    [SerializeField] Interactable settingsToggle;
//    [SerializeField] Interactable deleteToggle;
//    public Interactable DeleteToggle { get { return deleteToggle; } }
//    List<Interactable> handMenuToggles;

//    [Space(10)]
//    [Header("Panels")]
//    [SerializeField] GameObject libraryPanel;
//    [SerializeField] GameObject drawPanel;
//    [SerializeField] GameObject settingsPanel;
//    List<GameObject> panels;

//    [Space(10)]
//    [Header("Dissonance")]
//    [SerializeField] Interactable muteToggle;
//    [SerializeField] private float defaultVolume = 1f;
//    [SerializeField] private float defaultRemoteVolume = 1f;
//    [SerializeField] private PinchSlider micVolumeSliderObject;
//    [SerializeField] private TextMeshPro micVolumeSliderValueText;

//    private void Awake()
//    {
//        micVolumeSliderObject.OnValueUpdated.AddListener(OnMicVolumeSliderUpdated);
//        micVolumeSliderObject.OnInteractionEnded.AddListener(OnMicVolumeSliderInteractionEnded);

//        handMenuToggles = new List<Interactable>();
//        handMenuToggles.Add(selectToggle);
//        handMenuToggles.Add(libraryToggle);
//        handMenuToggles.Add(drawToggle);
//        handMenuToggles.Add(settingsToggle);
//        handMenuToggles.Add(deleteToggle);

//        panels = new List<GameObject>();
//        panels.Add(libraryPanel);
//        panels.Add(drawPanel);
//        panels.Add(settingsPanel);
//    }

//    public void OnHandMenuTogglePressed(Interactable _toggle)
//    {
//        for (int i = 0; i < panels.Count; i++)
//        {
//            panels[i].SetActive(false);
//        }

//        for (int i = 0; i < handMenuToggles.Count; i++)
//        {
//            if (handMenuToggles[i] != _toggle)
//                handMenuToggles[i].IsToggled = false;
//        }

//        //Select Toggle or Delete Toggle will allow Collider and BoundsControl for manipulation
//        if (_toggle == selectToggle)
//            LibraryManager.Instance.OnHandMenuSelectOrDeleteToggle(selectToggle.IsToggled, "Select");
//        else if (_toggle == deleteToggle)
//            LibraryManager.Instance.OnHandMenuSelectOrDeleteToggle(true, "Delete");
//        else
//            LibraryManager.Instance.OnHandMenuSelectOrDeleteToggle(false, "null");

//        PointerIconHandler.Instance.UpdateIconState(deleteToggle.IsToggled);

//        ColourPaletteController.Instance.ToggleDrawingEnabled(drawToggle.IsToggled);
//        LineDrawTest.Instance.ShowBounds = deleteToggle.IsToggled;

//        libraryPanel.SetActive(libraryToggle.IsToggled);
//        drawPanel.SetActive(drawToggle.IsToggled);
//        settingsPanel.SetActive(settingsToggle.IsToggled);
//    }

//    public void ToggleMute()
//    {
//        DissonanceReferences.Instance.DissonanceComms.IsMuted = muteToggle.IsToggled;
//        DissonanceReferences.Instance.PlayerPrefab.GetComponent<FishNetPlayer>().OnMuteUpdateHandler(muteToggle.IsToggled); //Hacky way to get local player to update Mic Icon
        
//        LocalMuteIndicator.Instance.StartMuteCheck = muteToggle.IsToggled;
//    }

//    public void OnMicVolumeSliderUpdated(SliderEventData e)
//    {
//        SetMicVolume(e.NewValue);
//    }

//    public void OnMicVolumeSliderInteractionEnded(SliderEventData e)
//    {
//        //Also show Muted Icon if mic slider is 0
//        //Reason for implementing on slider interaction ended is due to not wanting to send unnecessary updates in network if this was done in OnSliderUpdated
//        //Also, not liking how this is done, but time constraints :(

//        if (!muteToggle.IsToggled)
//        {
//            float currentVolume = (float)Math.Round(e.NewValue, 2);
        
//            if (currentVolume > 0)
//                DissonanceReferences.Instance.PlayerPrefab.GetComponent<FishNetPlayer>().OnMuteUpdateHandler(false);
//            else
//                DissonanceReferences.Instance.PlayerPrefab.GetComponent<FishNetPlayer>().OnMuteUpdateHandler(true);
//        }
//    }

//    public void SetMicVolume(float volume)
//    {
//        if (DissonanceReferences.Instance == null || DissonanceReferences.Instance.VoiceBroadcastTrigger == null)
//            return;

//        volume = (float)Math.Round(volume, 2);

//        DissonanceReferences.Instance.VoiceBroadcastTrigger.ActivationFader.Volume = volume;
//        DissonanceReferences.Instance.VoiceBroadcastTrigger.ColliderTriggerFader.Volume = volume;

//        if (volume >= 1)
//            micVolumeSliderValueText.text = "100%";
//        else
//            micVolumeSliderValueText.text = volume * 100 + "%";
//    }

//    public void OnRecentrePressed()
//    {
//        TableController.Instance.RecentreOnClick();
//    }

//    public void OnClearAllPressed()
//    {
//        LineDrawTest.Instance.DeleteAllLines();
//        LibraryManager.Instance.ServerRPC_DespawnAll();
//    }
//}
