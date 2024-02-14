using FishNet.Broadcast;
using FishNet.Connection;
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// IBroadcast data
/// </summary>
public struct ServerDefaultDataSetting_BC : IBroadcast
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

public struct ServerCurDataSetting_BC : IBroadcast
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

public struct SpawnData_BC : IBroadcast
{
    public SpawnObjIndex spawnObjIndex;
    public bool isSpawnable;
    public string objName;
    public NetworkConnection networkConnection;
}

public struct SpawnDeleteData_BC : IBroadcast
{
    public SpawnObjIndex spawnObjIndex;
    public bool isDeleteable;
    public string objName;
    public NetworkConnection networkConnection;
}

public struct PlayerList_BC : IBroadcast
{
    public List<PlayerInfoClass> playerList;
}
public struct PlayerListSend_BC : IBroadcast
{
    public int playerID;
    public PlayerType playerType;
}
/// <summary>
/// Classes
/// </summary>
[SerializeField]
public class ServerDataSetting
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

[SerializeField]
public class InteractableObjectSetting
{
    public int chairLimit;
    public int sofaLimit;
    public int tableLimit;
    public int ceilingFanLimit;
    public int ceilingLampLimit;
    public int wallPhotoFrameLimit;
}

public enum SpawnObjIndex
{
    chair,
    sofa,
    table,
    ceilingFan, 
    ceilingLamp,
    wallPhotoFrame
}

[Serializable]
public class PlayerInfoClass
{
    public int playerID;
    public PlayerType playerType;
    public int playerPos;
}
[Serializable]
public enum PlayerType
{
    empty,
    player,
    coach
}

