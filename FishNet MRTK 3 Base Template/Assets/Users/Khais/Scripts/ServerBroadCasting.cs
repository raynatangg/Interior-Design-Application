using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Connection;
using FishNet.Object.Synchronizing;
using System.IO;
using FishNet.Serializing;
using UnityEngine.UI;
using FishNet.Broadcast;
using FishNet;
using Unity.VisualScripting;
using FishNet.Transporting;
using JetBrains.Annotations;

public class ServerBroadCasting : SingletonNetworkBehaviour<ServerBroadCasting>
{
    //[SyncVar]
    [SerializeField]
    public ServerDataSetting serverDataSetting;
    [SerializeField]
    public ServerDataSetting CurServerDataSetting;

    //[SyncVar]
    public List<int> idList = new List<int>();

    public Text text;

    private void OnEnable()
    {
        InstanceFinder.ClientManager.RegisterBroadcast<ServerDataSetting_BC>(OnReceiveServerSettingBroadcast);
       InstanceFinder.ServerManager.RegisterBroadcast<ServerDataSetting_BC>(OnReceiveClientServerSettingBroadcast);
    }

    private void OnDisable()
    {
        InstanceFinder.ClientManager.UnregisterBroadcast<ServerDataSetting_BC>(OnReceiveServerSettingBroadcast);
       InstanceFinder.ServerManager.UnregisterBroadcast<ServerDataSetting_BC>(OnReceiveClientServerSettingBroadcast);
       
    }
    public override void OnStartServer()
    {
        base.OnStartServer();
        base.NetworkManager.ServerManager.OnRemoteConnectionState += ServerManager_OnRemoteConnectionState;
        StartCoroutine(loadStreamingAssetFile());
        
    }
    private void Update()
    {
        if(Input.GetKeyUp(KeyCode.A))
        {
            ServerBroadCastSetting();
        }
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (InstanceFinder.IsClient)
        {
            OnClientBroadCastSettingRequest();
        }
    }
    private void ServerManager_OnRemoteConnectionState(NetworkConnection arg1, FishNet.Transporting.RemoteConnectionStateArgs arg2)
    {
        if (arg2.ConnectionState == FishNet.Transporting.RemoteConnectionState.Started)
        {
            if (InstanceFinder.IsServer)
            {
               // Debug.Log("On Player Join then Server BroadCast::" + serverDataSetting.playerJoinLimit);
                //ServerBroadCastSetting();
            }
        }
    }
  
    IEnumerator loadStreamingAssetFile()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "serverConfig.json");

        string result;

        if (filePath.Contains("://") || filePath.Contains(":///"))
        {
            WWW www = new WWW(filePath);
            yield return www;
            result = www.text;
        }
        else
        {
            result = System.IO.File.ReadAllText(filePath);
        }
        serverDataSetting = JsonHelper.Instance.ServerDataSettingFromJSon(result);
        CurServerDataSetting = serverDataSetting;
        //SetServerSettingServer(serverDataSetting);

    }
    /// <summary>
    /// On BroadCast
    /// </summary>
    //////////////////////////////////////////////////////////////////////////////////////
    private void ServerBroadCastSetting()
    {
        InstanceFinder.ServerManager.Broadcast(new ServerDataSetting_BC()
        {
            playerJoinLimit = CurServerDataSetting.playerJoinLimit,
            chairLimit = CurServerDataSetting.chairLimit,
            sofaLimit = CurServerDataSetting.sofaLimit,
            tableLimit = CurServerDataSetting.tableLimit,
            ceilingFanLimit = CurServerDataSetting.ceilingFanLimit,
            ceilingLampLimit = CurServerDataSetting.ceilingLampLimit,
            wallPhotoFrameLimit = CurServerDataSetting.wallPhotoFrameLimit,
            coachJoinLimit = CurServerDataSetting.coachJoinLimit
        });
    }

    private void OnClientBroadCastSettingRequest()
    {
        InstanceFinder.ClientManager.Broadcast(new ServerDataSetting_BC());
    }

    /// <summary>
    /// On Receive BroadCast
    /// </summary>
    //////////////////////////////////////////////////////////////////////////////////////
    private void OnReceiveServerSettingBroadcast(ServerDataSetting_BC setting_BC)//Receive Server BroadCast
    {
        ServerDataSetting setting = new ServerDataSetting();
        setting.playerJoinLimit = setting_BC.playerJoinLimit;
        setting.chairLimit = setting_BC.chairLimit;
        setting.sofaLimit = setting_BC.sofaLimit;
        setting.tableLimit = setting_BC.tableLimit;
        setting.ceilingFanLimit = setting_BC.ceilingFanLimit;
        setting.ceilingLampLimit = setting_BC.ceilingLampLimit;
        setting.wallPhotoFrameLimit = setting_BC.wallPhotoFrameLimit;
        setting.coachJoinLimit = setting_BC.coachJoinLimit;
        serverDataSetting = setting;
        text.text = serverDataSetting.playerJoinLimit.ToString();
    }

    private void OnReceiveClientServerSettingBroadcast(NetworkConnection networkConnection, ServerDataSetting_BC setting_BC)//Receive Client BroadCast
    {
        ServerBroadCastSetting();
    }

}
public struct ServerDataSetting_BC : IBroadcast
{
    public int playerJoinLimit;
    public int chairLimit;
    public int sofaLimit;
    public int tableLimit;
    public int ceilingFanLimit;
    public int ceilingLampLimit;
    public int wallPhotoFrameLimit;
    public int coachJoinLimit;
}
