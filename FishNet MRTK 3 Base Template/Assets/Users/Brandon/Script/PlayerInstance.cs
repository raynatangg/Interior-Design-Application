using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInstance : NetworkBehaviour
{
    public static PlayerInstance instance;

    public PlayerScript playerScript;

    public GameObject deleteObj;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }

    private void Start() {
        ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += ServerRPC_DespawnItem;
    }

    //private void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
    //    if (deleteObj) {
    //        Debug.LogError("Receive Delete Approval");
    //        ServerRPC_DespawnItem();
    //    };
    //}

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_DespawnItem(SpawnDeleteData_BC spawnData_BC) {

        Debug.LogError("Deleting");
        //if (deleteObj == null) return;
        ServerManager.Despawn(deleteObj);
    }
}
