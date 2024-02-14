using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Connection;
using System.IO;
using FishNet;
using System;

public class ServerBroadCasting : SingletonNetworkBehaviour<ServerBroadCasting> {
    //[SyncVar]
    [SerializeField]
    public ServerDataSetting DefaultServerDataSetting;
    [SerializeField]
    public ServerDataSetting CurServerDataSetting;

    //[SyncVar]
    public List<int> idList = new List<int>();

    public delegate void OnClientReceiveSpawnObjApproval(SpawnData_BC spawnData_BC);
    public delegate void OnClientReceiveDeletedSpawnObjApproval(SpawnDeleteData_BC spawnData_BC);
    public delegate void OnClientReceiveCurData();
    public delegate void OnReceiveDefaultData();
    public delegate void OnUpdatePlayerList(List<PlayerInfoClass> playerList);
    public delegate void OnReceiveCientSendPlayerListData(PlayerListSend_BC playerListSend_BC );


    public OnClientReceiveDeletedSpawnObjApproval onClientReceiveDeletedSpawnObjApproval;
    public OnClientReceiveSpawnObjApproval onClientReceiveSpawnObjApproval;
    public OnClientReceiveCurData onClientReceiveCurData;
    public OnReceiveDefaultData onReceiveDefaultData;
    public OnUpdatePlayerList onUpdatePlayerList;
    public OnReceiveCientSendPlayerListData onReceiveCientSendPlayerListData;
    private void OnEnable() {
        InstanceFinder.ClientManager.RegisterBroadcast<ServerDefaultDataSetting_BC>(OnReceiveServerSettingBroadcast);
        InstanceFinder.ServerManager.RegisterBroadcast<ServerDefaultDataSetting_BC>(OnReceiveClientServerSetting);

        InstanceFinder.ClientManager.RegisterBroadcast<ServerCurDataSetting_BC>(OnReceiveServerCurSettingBroadcast);
        InstanceFinder.ServerManager.RegisterBroadcast<ServerCurDataSetting_BC>(OnReceiveClientCurServerSetting);

        InstanceFinder.ServerManager.RegisterBroadcast<SpawnData_BC>(OnReceiveClientSpawnRequest);
        InstanceFinder.ClientManager.RegisterBroadcast<SpawnData_BC>(OnReceiveServerSpawnApproval);

        InstanceFinder.ServerManager.RegisterBroadcast<SpawnDeleteData_BC>(OnReceiveClientSpawnObjectDeleteRequest);
        InstanceFinder.ClientManager.RegisterBroadcast<SpawnDeleteData_BC>(OnReceiveServerSpawnDeleteResponse);

        InstanceFinder.ServerManager.RegisterBroadcast<PlayerList_BC>(OnClientReceivePlayerListBroadCastRequest);
        InstanceFinder.ClientManager.RegisterBroadcast<PlayerList_BC>(OnReceivePlayerListBroadCast);


        InstanceFinder.ServerManager.RegisterBroadcast<PlayerListSend_BC>(OnClientSendPlayerListBroadCast);
    }

    

    private void OnDisable() {
        InstanceFinder.ClientManager.UnregisterBroadcast<ServerDefaultDataSetting_BC>(OnReceiveServerSettingBroadcast);
        InstanceFinder.ServerManager.UnregisterBroadcast<ServerDefaultDataSetting_BC>(OnReceiveClientServerSetting);

        InstanceFinder.ServerManager.UnregisterBroadcast<SpawnData_BC>(OnReceiveClientSpawnRequest);
        InstanceFinder.ClientManager.UnregisterBroadcast<SpawnData_BC>(OnReceiveServerSpawnApproval);

        InstanceFinder.ServerManager.UnregisterBroadcast<SpawnDeleteData_BC>(OnReceiveClientSpawnObjectDeleteRequest);
        InstanceFinder.ClientManager.UnregisterBroadcast<SpawnDeleteData_BC>(OnReceiveServerSpawnDeleteResponse);

        InstanceFinder.ServerManager.UnregisterBroadcast<PlayerList_BC>(OnClientReceivePlayerListBroadCastRequest);
        InstanceFinder.ClientManager.UnregisterBroadcast<PlayerList_BC>(OnReceivePlayerListBroadCast);

    }



    public override void OnStartServer() {
        base.OnStartServer();
        base.NetworkManager.ServerManager.OnRemoteConnectionState += ServerManager_OnRemoteConnectionState;
        StartCoroutine(loadStreamingAssetFile());

    }
    private void Update() {
        if (Input.GetKeyUp(KeyCode.A)) {
            ServerBroadCastSetting();
        }
    }

    public override void OnStartClient() {
        base.OnStartClient();
        if (InstanceFinder.IsClient) {
            OnClientDefaultSetting_Request();
        }
    }
    private void ServerManager_OnRemoteConnectionState(NetworkConnection arg1, FishNet.Transporting.RemoteConnectionStateArgs arg2) {
        if (arg2.ConnectionState == FishNet.Transporting.RemoteConnectionState.Started) {
            if (InstanceFinder.IsServer) {
                // Debug.Log("On Player Join then Server BroadCast::" + serverDataSetting.playerJoinLimit);
                //ServerBroadCastSetting();
            }
        }
    }

    IEnumerator loadStreamingAssetFile() {
        string filePath = Path.Combine(Application.streamingAssetsPath, "serverConfig.json");

        string result;

        if (filePath.Contains("://") || filePath.Contains(":///")) {
            WWW www = new WWW(filePath);
            yield return www;
            result = www.text;
        } else {
            result = System.IO.File.ReadAllText(filePath);
        }
        DefaultServerDataSetting = JsonHelper.Instance.ServerDataSettingFromJSon(result);
        //onReceiveDefaultData();
        //CurServerDataSetting = DefaultServerDataSetting;
        SetDefaultValue();
        InstanceFinder.TransportManager.Transport.SetMaximumClients(CurServerDataSetting.playerJoinLimit);
        //SetServerSettingServer(serverDataSetting);

    }

    private void SetDefaultValue() {
        CurServerDataSetting = new ServerDataSetting() {
            playerJoinLimit = DefaultServerDataSetting.playerJoinLimit,
            chairLimit = DefaultServerDataSetting.chairLimit,
            sofaLimit = DefaultServerDataSetting.sofaLimit,
            tableLimit = DefaultServerDataSetting.tableLimit,
            ceilingFanLimit = DefaultServerDataSetting.ceilingFanLimit,
            ceilingLampLimit = DefaultServerDataSetting.ceilingLampLimit,
            wallPhotoFrameLimit = DefaultServerDataSetting.wallPhotoFrameLimit,
            coachJoinLimit = DefaultServerDataSetting.coachJoinLimit
        };
        onReceiveDefaultData();
    }
    /// <summary>
    /// On BroadCast
    /// </summary>
    //////////////////////////////////////////////////////////////////////////////////////
    private void ServerBroadCastSetting() // server BroadCast the Setting
    {
        InstanceFinder.ServerManager.Broadcast(new ServerDefaultDataSetting_BC() {
            playerJoinLimit = DefaultServerDataSetting.playerJoinLimit,
            chairLimit = DefaultServerDataSetting.chairLimit,
            sofaLimit = DefaultServerDataSetting.sofaLimit,
            tableLimit = DefaultServerDataSetting.tableLimit,
            ceilingFanLimit = DefaultServerDataSetting.ceilingFanLimit,
            ceilingLampLimit = DefaultServerDataSetting.ceilingLampLimit,
            wallPhotoFrameLimit = DefaultServerDataSetting.wallPhotoFrameLimit,
            coachJoinLimit = DefaultServerDataSetting.coachJoinLimit
        });
    }

    private void ServerBroadCastCurSetting() // server BroadCast the Current Setting
    {
        InstanceFinder.ServerManager.Broadcast(new ServerCurDataSetting_BC() {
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

    public void ServerBroadCastPlayerList(List<PlayerInfoClass> _playerList)  // server BroadCast the player list
    {
        InstanceFinder.ServerManager.Broadcast(new PlayerList_BC() { 
            playerList = _playerList
        });
    }

    private void OnClientDefaultSetting_Request()// client request Default Setting
    {
        InstanceFinder.ClientManager.Broadcast(new ServerDefaultDataSetting_BC());
        InstanceFinder.ClientManager.Broadcast(new ServerCurDataSetting_BC());
    }
    public void OnClientSendPlayerListData(int id , PlayerType playerType)// client send player list data
    {
        Debug.LogWarning("Testing1----------------------");
        InstanceFinder.ClientManager.Broadcast(new PlayerListSend_BC()
        {
            playerID = id,
            playerType = playerType

        });
    }
    //---------------------------------------------------------------------------------------------------------------------//
    /// <summary>
    /// Spawn Object and Delete object reuqest
    /// </summary>
    /// <param name="spawnObjIndex"></param>
    public void OnClientSpawn_Request(SpawnObjIndex spawnObjIndex, string objName)// client request spawn
    {
        InstanceFinder.ClientManager.Broadcast(new SpawnData_BC() {
            spawnObjIndex = spawnObjIndex,
            isSpawnable = false,
            objName = objName,
            networkConnection = null
        });
    }
    public void OnClientSpawnObjectDelete_Request(SpawnObjIndex spawnObjIndex, string objName)// client request spawn object delete
    {
        Debug.LogError("Received Signal From Client");
        InstanceFinder.ClientManager.Broadcast(new SpawnDeleteData_BC() {
            spawnObjIndex = spawnObjIndex,
            isDeleteable = false,
            objName = objName,
            networkConnection = null
        });
    }
    private void OnClientSpawnRequest_CallBack(NetworkConnection networkConnection, SpawnData_BC spawnData_BC) //client requested spawn , server Broadcast 
    {
        SwitchSpawnRequestResponse(networkConnection, spawnData_BC);
    }
    private void OnClientSpawnObjDeleteRequest_CallBack(NetworkConnection networkConnection, SpawnDeleteData_BC spawnDeleteData_BC) //client requested spawn obj delete, server Broadcast 
    {
        SwitchSpawnObjDeleteRequestResponse(networkConnection,spawnDeleteData_BC);
    }

    private void OnServerBroadcastSpawnRequest(SpawnData_BC spawnData_BC)//server braodcast spawnable
    {
        InstanceFinder.ServerManager.Broadcast(new SpawnData_BC() {
            spawnObjIndex = spawnData_BC.spawnObjIndex,
            isSpawnable = spawnData_BC.isSpawnable,
            objName = spawnData_BC.objName,
            networkConnection = spawnData_BC.networkConnection

        });
    }
    private void OnServerBroadcastSpawnObjDeleteRequest(SpawnDeleteData_BC SpawnDeleteData_BC)//server braodcast spawnable delete
    {
        InstanceFinder.ServerManager.Broadcast(new SpawnDeleteData_BC() {
            spawnObjIndex = SpawnDeleteData_BC.spawnObjIndex,
            isDeleteable = SpawnDeleteData_BC.isDeleteable,
            objName = SpawnDeleteData_BC.objName

        });
    }

    public void ClientBroadCastPlayerListRequest()  // client BroadCast the player list rquest
    {
        InstanceFinder.ClientManager.Broadcast(new PlayerList_BC()
        {
            playerList = new List<PlayerInfoClass>()
        }) ;
    }
    //---------------------------------------------------------------------------------------------------------------------------//
    /// <summary>
    /// On Receive BroadCast
    /// </summary>
    //////////////////////////////////////////////////////////////////////////////////////
    private void OnReceiveServerSettingBroadcast(ServerDefaultDataSetting_BC setting_BC)//Receive Server BroadCast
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
        DefaultServerDataSetting = setting;
    }

    private void OnReceiveServerCurSettingBroadcast(ServerCurDataSetting_BC setting_BC)//Receive Server BroadCast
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
        CurServerDataSetting = setting;
        onClientReceiveCurData();
        // Inventory.instance.ShowSplittedList();
    }

    private void OnReceivePlayerListBroadCast(PlayerList_BC playerList)
    {
        onUpdatePlayerList(playerList.playerList);
    }

    private void OnReceiveClientServerSetting(NetworkConnection networkConnection, ServerDefaultDataSetting_BC setting_BC)//Receive Client BroadCast for Setting
    {
        ServerBroadCastSetting();
    }
    private void OnReceiveClientCurServerSetting(NetworkConnection networkConnection, ServerCurDataSetting_BC setting_BC)//Receive Client BroadCast for cur Setting
    {
        ServerBroadCastCurSetting();
    }
    //----------------------------------------------------------------------------------------------------------------------------------------------------------------//
    /// <summary>
    /// spawn and delete object , on receive
    /// </summary>
    /// 
    private void OnClientReceivePlayerListBroadCastRequest(NetworkConnection networkConnection, PlayerList_BC playerList)
    {
        ServerBroadCastPlayerList(PlayerInfoGetSet.Instance.playerList);
    }
    private void OnReceiveClientSpawnRequest(NetworkConnection networkConnection, SpawnData_BC spawnData_BC)//Receive Client spawn request
    {
        OnClientSpawnRequest_CallBack(networkConnection, spawnData_BC);
    }

    private void OnReceiveClientSpawnObjectDeleteRequest(NetworkConnection connection, SpawnDeleteData_BC spawnDeleteData_BC)//Receive Client spawn object delete request
    {
        OnClientSpawnObjDeleteRequest_CallBack(connection,spawnDeleteData_BC);
    }
    private void OnReceiveServerSpawnApproval(SpawnData_BC spawnData_BC)//Receive Server Spawn Approval
    {
        //current spawn index from server
        SpawnObjIndex objIndex = spawnData_BC.spawnObjIndex;
        //current approval
        bool isSpawnable = spawnData_BC.isSpawnable;

        onClientReceiveSpawnObjApproval(spawnData_BC);

    }

    private void OnReceiveServerSpawnDeleteResponse(SpawnDeleteData_BC spawnData_BC)//Receive Server Spawn Delete Response
    {
        //current spawn object index from server to delete
        SpawnObjIndex objIndex = spawnData_BC.spawnObjIndex;
        Debug.LogError("Received Approval Broadcasting To All Client");
        onClientReceiveDeletedSpawnObjApproval(spawnData_BC);

    }

    private void OnClientSendPlayerListBroadCast(NetworkConnection arg1, PlayerListSend_BC playerListSend_BC)
    {
        onReceiveCientSendPlayerListData(playerListSend_BC);
    }

    //------------------------------------------------------------------------------------------------------------------------------------------------------------------//
    private void SwitchSpawnRequestResponse(NetworkConnection networkConnection, SpawnData_BC spawnData_BC) {
        switch (spawnData_BC.spawnObjIndex) {
            case SpawnObjIndex.chair:
            if (CurServerDataSetting.chairLimit > 0) {
                CurServerDataSetting.chairLimit--;
                spawnData_BC.isSpawnable = true;
            } else {
                spawnData_BC.isSpawnable = false;
            }
            break;
            case SpawnObjIndex.sofa:
            if (CurServerDataSetting.sofaLimit > 0) {
                CurServerDataSetting.sofaLimit--;
                spawnData_BC.isSpawnable = true;
            } else {
                spawnData_BC.isSpawnable = false;
            }
            break;
            case SpawnObjIndex.table:
            if (CurServerDataSetting.tableLimit > 0) {
                CurServerDataSetting.tableLimit--;
                spawnData_BC.isSpawnable = true;
            } else {
                spawnData_BC.isSpawnable = false;
            }
            break;
            case SpawnObjIndex.ceilingFan:
            if (CurServerDataSetting.ceilingFanLimit > 0) {
                CurServerDataSetting.ceilingFanLimit--;
                spawnData_BC.isSpawnable = true;
            } else {
                spawnData_BC.isSpawnable = false;
            }
            break;
            case SpawnObjIndex.ceilingLamp:
            if (CurServerDataSetting.ceilingLampLimit > 0) {
                CurServerDataSetting.ceilingLampLimit--;
                spawnData_BC.isSpawnable = true;
            } else {
                spawnData_BC.isSpawnable = false;
            }
            break;
            case SpawnObjIndex.wallPhotoFrame:
            if (CurServerDataSetting.wallPhotoFrameLimit > 0) {
                CurServerDataSetting.wallPhotoFrameLimit--;
                spawnData_BC.isSpawnable = true;
            } else {
                spawnData_BC.isSpawnable = false;
            }
            break;
        }
        spawnData_BC.networkConnection = networkConnection;
        // Inventory.instance.ShowSplittedList();
        ServerBroadCastCurSetting();
        OnServerBroadcastSpawnRequest(spawnData_BC);
    }

    private void SwitchSpawnObjDeleteRequestResponse(NetworkConnection networkConnection, SpawnDeleteData_BC SpawnDeleteData_BC) {
        switch (SpawnDeleteData_BC.spawnObjIndex) {
            case SpawnObjIndex.chair:
            if (CurServerDataSetting.chairLimit < DefaultServerDataSetting.chairLimit) {
                CurServerDataSetting.chairLimit++;
            }

            break;
            case SpawnObjIndex.sofa:
            if (CurServerDataSetting.sofaLimit < DefaultServerDataSetting.sofaLimit) {
                CurServerDataSetting.sofaLimit++;
            }
            break;
            case SpawnObjIndex.table:
            if (CurServerDataSetting.tableLimit < DefaultServerDataSetting.tableLimit) {
                CurServerDataSetting.tableLimit++;
            }
            break;
            case SpawnObjIndex.ceilingFan:
            if (CurServerDataSetting.ceilingFanLimit < DefaultServerDataSetting.ceilingFanLimit) {
                CurServerDataSetting.ceilingFanLimit++;
            }
            break;
            case SpawnObjIndex.ceilingLamp:
            if (CurServerDataSetting.ceilingLampLimit < DefaultServerDataSetting.ceilingLampLimit) {
                CurServerDataSetting.ceilingLampLimit++;
            }
            break;
            case SpawnObjIndex.wallPhotoFrame:
            if (CurServerDataSetting.wallPhotoFrameLimit < DefaultServerDataSetting.wallPhotoFrameLimit) {
                CurServerDataSetting.wallPhotoFrameLimit++;
            }
            break;
        }
        SpawnDeleteData_BC.isDeleteable = true;
        SpawnDeleteData_BC.networkConnection = networkConnection;
        ServerBroadCastCurSetting();
        OnServerBroadcastSpawnObjDeleteRequest(SpawnDeleteData_BC);
    }
}