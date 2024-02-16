using FishNet.Object;
using FishNet.Object.Synchronizing;
using MixedReality.Toolkit.SpatialManipulation;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnedObjectScript : NetworkBehaviour
{
    public Model_SO objData;
    ObjectManipulator objManipulator;

    [SyncVar(OnChange = nameof(Testing))] public bool isSnap = false;
    private void Start() {
        objManipulator = gameObject.GetComponent<ObjectManipulator>();
    }

    public void ObjectBeingDelete() {
        if (PlayerInstance.instance.playerScript.currentState != TypeOfState.Deleting) return;
        if (PlayerInstance.instance.deleteObj == this.gameObject) return;
        objManipulator.enabled = false;
        SettingObjectToDelete();

        if(objData != null) {
            ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void SettingObjectToDelete() {
        PlayerInstance.instance.deleteObj = this.gameObject;
    }

    private void Testing(bool prev, bool next, bool isServer) {

    }
}
