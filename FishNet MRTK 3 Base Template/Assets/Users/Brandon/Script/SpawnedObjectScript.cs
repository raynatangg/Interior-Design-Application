using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnedObjectScript : NetworkBehaviour
{
    public Model_SO objData;

    public bool isReceivedDeleteOrder = false;
    //[SyncVar(OnChange = nameof(OnReceiveDeleteOrder))] public bool isReceivedDeleteOrder = false;

    private void OnReceiveDeleteOrder(bool prev, bool next, bool asServer) {
    //    if (objData) {
            //ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
        //} else {
        //    ServerRPC_DespawnItem(this.gameObject);
        //};
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_DespawnItem(GameObject _itemToDespawn) {
        //isDeleteSignalSent = false;
        //deleteObj = null;
        ServerManager.Despawn(_itemToDespawn);
    }
}
