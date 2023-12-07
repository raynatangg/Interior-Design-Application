//using Dissonance;
//using Dissonance.Integrations.FishNet;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Events;

//public class DissonanceReferences : MonoBehaviour
//{
//    private VoiceBroadcastTrigger _voiceBroadcastTrigger;
//    [SerializeField] private UnityEvent OnReferencesUpdated;
//    public Action OnReferencesUpdatedAction;

//    public static DissonanceReferences Instance;

//    public DissonanceComms DissonanceComms { get; private set; }
//    public VoiceBroadcastTrigger VoiceBroadcastTrigger { get { return _voiceBroadcastTrigger; } }
//    public VoicePlayerState VoicePlayerState { get; private set; }

//    private IDissonancePlayer _player;
//    private GameObject _playerPrefab;
//    public GameObject PlayerPrefab { get { return _playerPrefab; } }


//    private Coroutine setupCoroutine = null;

//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;
//        else
//            Destroy(this.gameObject);
//    }


//    private void Initialise()
//    {
//#if UNITY_EDITOR
//        if (!ParrelSync.ClonesManager.IsClone())
//            DissonanceComms.IsMuted = true;
//#endif

//#if UNITY_STANDALONE_WIN
//        DissonanceComms.IsMuted = true;
//#endif
//    }

//    private void OnDisable()
//    {
//        RemoveReferences();

//        if (setupCoroutine != null)
//        {
//            StopCoroutine(setupCoroutine);
//            setupCoroutine = null;
//        }
//    }

//    public void SetPlayerPrefab(GameObject playerPrefab)
//    {
//        Debug.Log("SetPlayerPrefab");
//        _playerPrefab = playerPrefab;

//        if (setupCoroutine != null)
//        {
//            StopCoroutine(setupCoroutine);
//            setupCoroutine = null;
//        }

//        setupCoroutine = StartCoroutine(WaitForDissonanceSetup());
//    }

//    private IEnumerator WaitForDissonanceSetup()
//    {
//        Debug.Log("DissonanceReferences Setup");

//        yield return new WaitUntil(() => DissonanceFishNetComms.Instance != null);
//        yield return new WaitUntil(() => DissonanceFishNetComms.Instance.Comms != null);

//        Debug.Log("SetupReferences()");
//        SetupReferences();
//        setupCoroutine = null;
//    }

//    public void SetupReferences()
//    {
//        _player = _playerPrefab.GetComponent<IDissonancePlayer>();
//        _voiceBroadcastTrigger = _playerPrefab.GetComponent<VoiceBroadcastTrigger>();
//        DissonanceComms = DissonanceFishNetComms.Instance.Comms;
//        VoicePlayerState = DissonanceComms.FindPlayer(DissonanceComms.LocalPlayerName);

//        OnReferencesUpdated?.Invoke();
//        OnReferencesUpdatedAction?.Invoke();
//        Initialise();
//    }

//    public void RemoveReferences()
//    {
//        _player = null;
//        _playerPrefab = null;

//        DissonanceComms = null;
//        VoicePlayerState = null;
//    }
//}
