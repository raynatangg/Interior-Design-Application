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
    private void Start() {
        objManipulator = gameObject.GetComponent<ObjectManipulator>();
    }

    public void ObjectBeingDelete() {
        objManipulator.enabled = false;
        SettingObjectToDelete();
        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
    }

    [ServerRpc(RequireOwnership = false)]
    private void SettingObjectToDelete() {
        PlayerInstance.instance.deleteObj = this.gameObject;
    }
    public void DeleteLine() {
        DeleteLineServerSignal();
    }

    [ServerRpc(RequireOwnership = false)]
    private void DeleteLineServerSignal() {
        PlayerInstance.instance.deleteLineObj = this.gameObject;
    }
}
