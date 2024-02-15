using FishNet;
using FishNet.Object;
using MixedReality.Toolkit.SpatialManipulation;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class ObjClass {
    public GameObject obj;
    public bool active;
}

public class ObjectsActivation : NetworkBehaviour {
    [Header("Objects")]
    [Tooltip("Objects to activate when client started")] public ObjClass[] objsClient;
    [Tooltip("Objects to activate when server started")] public ObjClass[] objsServer;
    [Tooltip("Objects to activate when client spectator started")] public ObjClass[] objsSpect;

    [SerializeField] checkDevice checkDevice;

    #region Activation when server start/client join
    public override void OnStartServer() {
        base.OnStartServer();
        ActiveObjs(objsServer);
    }

    public override void OnStartClient() {
        base.OnStartClient();

        if(checkDevice.isSpectator){
            ActiveObjs(objsSpect);
        } else {
            ActiveObjs(objsClient);
        }
    }

    private void ActiveObjs(ObjClass[] objs) {
        foreach (ObjClass obj in objs) {
            obj.obj.SetActive(obj.active);
        }
    }
    #endregion
}
