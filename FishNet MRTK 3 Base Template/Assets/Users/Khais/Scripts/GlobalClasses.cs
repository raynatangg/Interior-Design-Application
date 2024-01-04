using FishNet.Broadcast;
using FishNet.Connection;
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
