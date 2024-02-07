using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInstance : NetworkBehaviour
{
    public static PlayerInstance instance;

    public PlayerScript playerScript;

    [SyncVar(OnChange =nameof(DeleteObj))] public GameObject deleteObj;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }

    private void Start() {
        //ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += DeleteSpawnedObj;
    }

    //private void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
    //    if (deleteObj) {
    //        Debug.LogError("Receive Delete Approval");
    //        ServerRPC_DespawnItem();
    //    };
    //}

    //[ServerRpc(RequireOwnership = false)]
    //private void ServerRPC_DespawnItem() {

    //    Debug.LogError("Deleting");
    //    //if (deleteObj == null) return;
    //    ServerManager.Despawn(deleteObj);
    //}

    [ServerRpc(RequireOwnership = false)]
    private void DeleteObj(GameObject prev, GameObject next, bool asServer) {
        if (deleteObj == null) return;
        Debug.LogError("Obj Destroyed");
        ServerManager.Despawn(deleteObj);
        ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += DespawnItem;
    }

    [ServerRpc(RequireOwnership = false)]
    private void DespawnItem(SpawnDeleteData_BC spawnData_BC) {
        if (deleteObj == null) return;
        ServerManager.Despawn(deleteObj);
    }
}
