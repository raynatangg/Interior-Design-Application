using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnedObjectScript : NetworkBehaviour
{
    public Model_SO objData;

    [SyncVar(OnChange = nameof(OnReceiveDeleteOrder))] public bool isReceivedDeleteOrder = false;

    private void OnReceiveDeleteOrder(bool prev, bool next, bool asServer) {
        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
    }

    public void ObjectBeingDelete() {
        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
    }
}
