using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DissonanceActivation : NetworkBehaviour {
    [SerializeField] GameObject[] objs;

    public override void OnStartServer() {
        base.OnStartServer();
        ActiveChatRoom();
    }

    public override void OnStartClient() {
        base.OnStartClient();
        ActiveChatRoom();
    }

    private void ActiveChatRoom() {
        foreach (GameObject obj in objs) {
            obj.SetActive(true);
        }
    }
}
