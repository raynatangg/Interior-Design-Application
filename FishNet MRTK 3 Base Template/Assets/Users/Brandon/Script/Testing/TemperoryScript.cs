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

public class TemperoryScript : NetworkBehaviour {
    public static TemperoryScript instance;

    [Header("Objects")]
    [Tooltip("Objects to activate when server/client started")] public ObjClass[] objs;
    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }

    #region Activation when server start/client join
    public override void OnStartServer() {
        base.OnStartServer();
        ActiveObjs();
    }

    public override void OnStartClient() {
        base.OnStartClient();
        ActiveObjs();
    }

    private void ActiveObjs() {
        foreach (ObjClass obj in objs) {
            obj.obj.SetActive(obj.active);
        }
    }
    #endregion
}
