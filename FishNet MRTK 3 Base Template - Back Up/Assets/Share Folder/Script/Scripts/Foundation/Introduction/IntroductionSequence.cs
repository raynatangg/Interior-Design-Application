//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using Microsoft.MixedReality.Toolkit.Experimental.UI;
//using System;
//using Microsoft.MixedReality.Toolkit.UI.HandCoach;

//public class IntroductionSequence : Singleton<IntroductionSequence>
//{
//    [Header("Visor")]
//    [SerializeField] GameObject visorCorners;
//    bool canVisorSpeechRepeat = true;
//    [SerializeField] HandInteractionHint visorHandcoach;

//    [Space(10)]
//    [Header("Username")]
//    [SerializeField] GameObject beginButton;
//    [SerializeField] GameObject nameKeyboard;
//    [SerializeField] GameObject nameConfirmButton;
//    public string playerName;
//    [SerializeField] MRTKTMPInputField nameInputField;
//    [SerializeField] HandInteractionHint nameInputHandcoach;

//    [Header("Avatar Selection")]
//    [SerializeField] private int defaultIndex = 0;
//    [SerializeField] GameObject avatarSelection;
//    public int playerAvatarIndex;
//    [SerializeField] private SpriteRenderer avatarImage;
//    [SerializeField] private List<Sprite> avatarSprites;
//    [SerializeField] private GameObject previousAvatarButton;
//    [SerializeField] private GameObject nextAvatarButton;


//    [Space(10)]
//    public ClientDiscovery clientDiscovery;

//    [SerializeField] AudioClip[] audioClipArr;

//    private void Start()
//    {
//        StartCoroutine(VisorSpeechLoop());
//    }

//    IEnumerator VisorSpeechLoop()
//    {
//        if (canVisorSpeechRepeat)
//        {
//            visorHandcoach.StartHintLoop();
//            AudioManager.Instance.PlayOneshot(AudioManager.AudioType.Voice, audioClipArr[0]);
//            yield return new WaitForSeconds(audioClipArr[0].length + 3f);
//            visorHandcoach.StopHintLoop();
//            StartCoroutine(VisorSpeechLoop());
//        }
//    }

//    public void BeginButtonOnClick()
//    {
//        canVisorSpeechRepeat = false;
//        AudioManager.Instance.StopPlayingAudio(AudioManager.AudioType.Voice);

//        StartCoroutine(BeginButtonDelay());
//    }

//    IEnumerator BeginButtonDelay()
//    {
//        yield return new WaitForSeconds(.3f);
//        visorCorners.SetActive(false);
//        beginButton.SetActive(false);

//        nameKeyboard.SetActive(true);
//        nameConfirmButton.SetActive(true);
//        AudioManager.Instance.PlayOneshot(AudioManager.AudioType.Voice, audioClipArr[1]);
//        nameInputHandcoach.StartHintLoop();
//    }

//    public void ConfirmNameOnClick()
//    {
//        AudioManager.Instance.StopPlayingAudio(AudioManager.AudioType.Voice);
//        StartCoroutine(ConfirmNameDelay());
//    }

//    IEnumerator ConfirmNameDelay()
//    {
//        yield return new WaitForSeconds(.3f);

//        nameKeyboard.SetActive(false);
//        nameConfirmButton.SetActive(false);

//        if (nameInputField.text != "")
//            playerName = nameInputField.text;
//        else
//            playerName = SystemInfo.deviceName;

//        avatarSelection.SetActive(true);
//        OnAvatarSelectionAppear();
//        PlayerNameTracker.SetName(playerName);
//        AudioManager.Instance.PlayOneshot(AudioManager.AudioType.Voice, audioClipArr[2]);
//    }

//    public void ConfirmAvatarOnClick()
//    {
//        AudioManager.Instance.StopPlayingAudio(AudioManager.AudioType.Voice);
//        StartCoroutine(ConfirmAvatarDelay());
//    }

//    IEnumerator ConfirmAvatarDelay()
//    {
//        yield return new WaitForSeconds(.3f);

//        avatarSelection.SetActive(false);

//        clientDiscovery.ConnectToStaticServer();
//    }

//    public void SessionLeft()
//    {
//        nameKeyboard.SetActive(true);
//        nameConfirmButton.SetActive(true);
//    }

//    public void OnAvatarSelectionAppear()
//    {
//        SelectAvatar(defaultIndex);
//    }

//    public void SelectAvatar(int index)
//    {
//        if (index < 0 || index >= avatarSprites.Count)
//            return;

//        playerAvatarIndex = index;

//        previousAvatarButton.SetActive(index != 0);
//        nextAvatarButton.SetActive(index < avatarSprites.Count - 1);
//        avatarImage.sprite = avatarSprites[index];
//    }

//    public void NextAvatarOnClick()
//    {
//        SelectAvatar(playerAvatarIndex + 1);
//    }

//    public void PreviousAvatarOnClick()
//    {
//        SelectAvatar(playerAvatarIndex - 1);
//    }
//}