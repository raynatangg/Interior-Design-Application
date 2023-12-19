using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ObjClass {
    public GameObject obj;
    public bool active;
}

public class DissonanceActivation : NetworkBehaviour {
    [SerializeField] ObjClass[] objs;
    [SerializeField] GameObject player;

    [SyncVar] int currentPlayerCount = -1;

    public override void OnStartServer() {
        base.OnStartServer();
        ActiveChatRoom();
    }

    public override void OnStartClient() {
        base.OnStartClient();
        ActiveChatRoom();
        currentPlayerCount += 1;
        Instantiate(player);
    }

    private void ActiveChatRoom() {
        foreach (ObjClass obj in objs) {
            obj.obj.SetActive(obj.active);
        }
    }
}
