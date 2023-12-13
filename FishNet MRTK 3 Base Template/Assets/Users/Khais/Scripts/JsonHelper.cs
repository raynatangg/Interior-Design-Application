using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JsonHelper : Singleton<JsonHelper>
{
    public ServerDataSetting ServerDataSettingFromJSon(string JsonText)
    {
        ServerDataSetting setting = JsonUtility.FromJson<ServerDataSetting>(JsonText);
        return setting;
    }
}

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
