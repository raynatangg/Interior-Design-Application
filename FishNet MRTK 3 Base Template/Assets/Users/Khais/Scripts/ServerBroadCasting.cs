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
using System;

public class ServerBroadCasting : SingletonNetworkBehaviour<ServerBroadCasting>
{
    //[SyncVar]
    [SerializeField]
    public ServerDataSetting DefaultServerDataSetting;
    [SerializeField]
    public ServerDataSetting CurServerDataSetting;

    //[SyncVar]
    public List<int> idList = new List<int>();

    public Text text;

    private void OnEnable()
    {
        InstanceFinder.ClientManager.RegisterBroadcast<ServerDataSetting_BC>(OnReceiveServerSettingBroadcast);
       InstanceFinder.ServerManager.RegisterBroadcast<ServerDataSetting_BC>(OnReceiveClientServerSetting);

        InstanceFinder.ServerManager.RegisterBroadcast<SpawnData_BC>(OnReceiveClientSpawnRequest);
        InstanceFinder.ClientManager.RegisterBroadcast<SpawnData_BC>(OnReceiveServerSpawnApproval);

        InstanceFinder.ServerManager.RegisterBroadcast<SpawnDeleteData_BC>(OnReceiveClientSpawnObjectDeleteRequest);
        InstanceFinder.ClientManager.RegisterBroadcast<SpawnDeleteData_BC>(OnReceiveServerSpawnDeleteResponse);
    }

    private void OnDisable()
    {
        InstanceFinder.ClientManager.UnregisterBroadcast<ServerDataSetting_BC>(OnReceiveServerSettingBroadcast);
       InstanceFinder.ServerManager.UnregisterBroadcast<ServerDataSetting_BC>(OnReceiveClientServerSetting);

        InstanceFinder.ServerManager.UnregisterBroadcast<SpawnData_BC>(OnReceiveClientSpawnRequest);
        InstanceFinder.ClientManager.UnregisterBroadcast<SpawnData_BC>(OnReceiveServerSpawnApproval);

        InstanceFinder.ServerManager.UnregisterBroadcast<SpawnDeleteData_BC>(OnReceiveClientSpawnObjectDeleteRequest);
        InstanceFinder.ClientManager.UnregisterBroadcast<SpawnDeleteData_BC>(OnReceiveServerSpawnDeleteResponse);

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
            OnClientDefaultSetting_Request();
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
        DefaultServerDataSetting = JsonHelper.Instance.ServerDataSettingFromJSon(result);
        CurServerDataSetting = DefaultServerDataSetting;
        InstanceFinder.TransportManager.Transport.SetMaximumClients(CurServerDataSetting.playerJoinLimit);
        //SetServerSettingServer(serverDataSetting);

    }
    /// <summary>
    /// On BroadCast
    /// </summary>
    //////////////////////////////////////////////////////////////////////////////////////
    private void ServerBroadCastSetting() // server BroadCast the Setting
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

    private void OnClientDefaultSetting_Request()// client request Default Setting
    {
        InstanceFinder.ClientManager.Broadcast(new ServerDataSetting_BC());
    }
//---------------------------------------------------------------------------------------------------------------------//
/// <summary>
/// Spawn Object and Delete object reuqest
/// </summary>
/// <param name="spawnObjIndex"></param>
    public void OnClientSpawn_Request(SpawnObjIndex spawnObjIndex)// client request spawn
    {
        InstanceFinder.ClientManager.Broadcast(new SpawnData_BC()
        {
            spawnObjIndex = spawnObjIndex,
            isSpawnable = false
        });
    }
    public void OnClientSpawnObjectDelete_Request(SpawnObjIndex spawnObjIndex)// client request spawn object delete
    {
        InstanceFinder.ClientManager.Broadcast(new SpawnDeleteData_BC()
        {
            spawnObjIndex = spawnObjIndex
        });
    }
    private void OnClientSpawnRequest_CallBack(SpawnObjIndex spawnObjIndex) //client requested spawn , server Broadcast 
    {
        SwitchSpawnRequestResponse(spawnObjIndex);
    }
    private void OnClientSpawnObjDeleteRequest_CallBack(SpawnObjIndex spawnObjIndex) //client requested spawn obj delete, server Broadcast 
    {
        SwitchSpawnRequestResponse(spawnObjIndex);
    }

    private void OnServerBroadcastSpawnRequest(SpawnObjIndex spawnObjIndex,bool isSpawnable)//server braodcast spawnable
    {
        InstanceFinder.ServerManager.Broadcast(new SpawnData_BC()
        {
            spawnObjIndex = spawnObjIndex,
            isSpawnable = isSpawnable
        });
    }
    private void OnServerBroadcastSpawnObjDeleteRequest(SpawnObjIndex spawnObjIndex)//server braodcast spawnable de;ete
    {
        InstanceFinder.ServerManager.Broadcast(new SpawnDeleteData_BC()
        {
            spawnObjIndex = spawnObjIndex,
        });
    }
    //---------------------------------------------------------------------------------------------------------------------------//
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
        DefaultServerDataSetting = setting;
        text.text = DefaultServerDataSetting.playerJoinLimit.ToString();
    }

    private void OnReceiveClientServerSetting(NetworkConnection networkConnection, ServerDataSetting_BC setting_BC)//Receive Client BroadCast for Setting
    {
        ServerBroadCastSetting();
    }
//----------------------------------------------------------------------------------------------------------------------------------------------------------------//
/// <summary>
/// spawn and delete object , on receive
/// </summary>
    private void OnReceiveClientSpawnRequest(NetworkConnection networkConnection, SpawnData_BC spawnData_BC)//Receive Client spawn request
    {
        OnClientSpawnRequest_CallBack(spawnData_BC.spawnObjIndex);
    }
    private void OnReceiveClientSpawnObjectDeleteRequest(NetworkConnection connection, SpawnDeleteData_BC spawnDeleteData_BC)//Receive Client spawn object delete request
    {
        OnClientSpawnObjDeleteRequest_CallBack(spawnDeleteData_BC.spawnObjIndex);
    }
    private void OnReceiveServerSpawnApproval(SpawnData_BC spawnData_BC)//Receive Server Spawn Approval
    {
        //current spawn index from server
       SpawnObjIndex objIndex = spawnData_BC.spawnObjIndex;
        //current approval
        bool isSpawnable = spawnData_BC.isSpawnable;

    }

    private void OnReceiveServerSpawnDeleteResponse(SpawnDeleteData_BC spawnData_BC)//Receive Server Spawn Delete Response
    {
        //current spawn object index from server to delete
        SpawnObjIndex objIndex = spawnData_BC.spawnObjIndex;

    }

    //------------------------------------------------------------------------------------------------------------------------------------------------------------------//
    private void SwitchSpawnRequestResponse(SpawnObjIndex spawnObjIndex)
    {
        switch (spawnObjIndex)
        {
            case SpawnObjIndex.chair:
                if (CurServerDataSetting.chairLimit > 0)
                {
                    CurServerDataSetting.chairLimit--;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnRequest(spawnObjIndex, true);
                }
                else
                {
                    OnServerBroadcastSpawnRequest(spawnObjIndex, false);
                }
                break;
            case SpawnObjIndex.sofa:
                if (CurServerDataSetting.sofaLimit > 0)
                {
                    CurServerDataSetting.sofaLimit--;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnRequest(spawnObjIndex, true);
                }
                else
                {
                    OnServerBroadcastSpawnRequest(spawnObjIndex, false);
                }
                break;
            case SpawnObjIndex.table:
                if (CurServerDataSetting.tableLimit > 0)
                {
                    CurServerDataSetting.tableLimit--;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnRequest(spawnObjIndex, true);
                }
                else
                {
                    OnServerBroadcastSpawnRequest(spawnObjIndex, false);
                }
                break;
            case SpawnObjIndex.ceilingFan:
                if (CurServerDataSetting.ceilingFanLimit > 0)
                {
                    CurServerDataSetting.ceilingFanLimit--;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnRequest(spawnObjIndex, true);
                }
                else
                {
                    OnServerBroadcastSpawnRequest(spawnObjIndex, false);
                }
                break;
            case SpawnObjIndex.ceilingLamp:
                if (CurServerDataSetting.ceilingLampLimit > 0)
                {
                    CurServerDataSetting.ceilingLampLimit--;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnRequest(spawnObjIndex, true);
                }
                else
                {
                    OnServerBroadcastSpawnRequest(spawnObjIndex, false);
                }
                break;
            case SpawnObjIndex.wallPhotoFrame:
                if (CurServerDataSetting.wallPhotoFrameLimit > 0)
                {
                    CurServerDataSetting.wallPhotoFrameLimit--;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnRequest(spawnObjIndex, true);
                }
                else
                {
                    OnServerBroadcastSpawnRequest(spawnObjIndex, false);
                }
                break;


        }
    }

    private void SwitchSpawnObjDeleteRequestResponse(SpawnObjIndex spawnObjIndex)
    {
        switch (spawnObjIndex)
        {
            case SpawnObjIndex.chair:
                if (CurServerDataSetting.chairLimit < DefaultServerDataSetting.chairLimit)
                {
                    CurServerDataSetting.chairLimit++;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnObjDeleteRequest(spawnObjIndex);
                }
                break;
            case SpawnObjIndex.sofa:
                if (CurServerDataSetting.sofaLimit < DefaultServerDataSetting.sofaLimit)
                {
                    CurServerDataSetting.sofaLimit++;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnObjDeleteRequest(spawnObjIndex);
                }
                break;
            case SpawnObjIndex.table:
                if (CurServerDataSetting.tableLimit < DefaultServerDataSetting.tableLimit)
                {
                    CurServerDataSetting.tableLimit++;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnObjDeleteRequest(spawnObjIndex);
                }
                break;
            case SpawnObjIndex.ceilingFan:
                if (CurServerDataSetting.ceilingFanLimit < DefaultServerDataSetting.ceilingFanLimit)
                {
                    CurServerDataSetting.ceilingFanLimit++;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnObjDeleteRequest(spawnObjIndex);
                }
                break;
            case SpawnObjIndex.ceilingLamp:
                if (CurServerDataSetting.ceilingLampLimit < DefaultServerDataSetting.ceilingLampLimit)
                {
                    CurServerDataSetting.ceilingLampLimit++;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnObjDeleteRequest(spawnObjIndex);
                }
                break;
            case SpawnObjIndex.wallPhotoFrame:
                if (CurServerDataSetting.wallPhotoFrameLimit < DefaultServerDataSetting.wallPhotoFrameLimit)
                {
                    CurServerDataSetting.wallPhotoFrameLimit++;
                    ServerBroadCastSetting();
                    OnServerBroadcastSpawnObjDeleteRequest(spawnObjIndex);
                }
                break;


        }
    }
}

