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
