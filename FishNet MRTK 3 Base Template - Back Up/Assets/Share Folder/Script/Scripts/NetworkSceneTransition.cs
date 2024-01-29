//using System.Collections;
//using FishNet;
//using FishNet.Managing;
//using FishNet.Managing.Scened;
//using FishNet.Transporting;
//using Microsoft.MixedReality.Toolkit.SceneSystem;
//using UnityEngine;
//using UnityEngine.UI;

//// NOTE: Modified code from "DebugMenuController"
//public class NetworkSceneTransition : MonoBehaviour
//{
//    [SerializeField]
//    private SceneInfo contentScene = SceneInfo.Empty;

//    private NetworkManager _networkManager;
//    private bool _startingAsHost;

//    private void Start()
//    {
//        _networkManager = InstanceFinder.NetworkManager;
//        _networkManager.ServerManager.OnServerConnectionState += ServerManager_OnServerConnectionState;
//    }

//    private void OnDestroy()
//    {
//        if (_networkManager == null) return;
//        _networkManager.ServerManager.OnServerConnectionState -= ServerManager_OnServerConnectionState;
//    }

//    private void ServerManager_OnServerConnectionState(ServerConnectionStateArgs obj)
//    {
//        if (obj.ConnectionState != LocalConnectionState.Started) return;
//        if (_startingAsHost && !_networkManager.IsHost)
//        {
//            StartCoroutine(DelayedLoadScene());
//            return;
//        }

//        LoadGameScene();
//    }

//    private IEnumerator DelayedLoadScene()
//    {
//        int attempts = 10;

//        while (attempts > 0 && !_networkManager.IsHost)
//        {
//            attempts--;
//            yield return new WaitForSeconds(1f);
//        }

//        if (attempts == 0)
//        {
//            Debug.LogError("Could not start client in host mode!");
//        }
//        else
//        {
//            LoadGameScene();
//        }
//    }

//    private void LoadGameScene()
//    {
//        var scene = SceneManager.GetScene(contentScene.Name);

//        var sld = new SceneLoadData(contentScene.Name);
//        sld.ReplaceScenes = ReplaceOption.None;

//        _networkManager.SceneManager.LoadGlobalScenes(sld);
//    }
//}
