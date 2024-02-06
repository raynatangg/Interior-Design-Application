using FishNet.Object;
using FishNet.Object.Synchronizing;
using MixedReality.Toolkit.SpatialManipulation;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnedObjectScript : NetworkBehaviour
{
    public Model_SO objData;
    //ObjectManipulator objManipulator;

    //[SyncVar(OnChange = nameof(OnReceiveDeleteOrder))] public bool isReceivedDeleteOrder = false;

    //private void OnReceiveDeleteOrder(bool prev, bool next, bool asServer) {
    //    gameObject.GetComponent<ObjectManipulator>().enabled = false;
    //    ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
    //}

    //private void Start() {
    //    objManipulator = gameObject.GetComponent<ObjectManipulator>();
    //}

    //public void ObjectBeingDelete() {
    //    if(PlayerInstance.instance.playerScript.currentState == TypeOfState.Deleting) {
    //        Debug.LogError("Signal Sent");
    //        gameObject.GetComponent<ObjectManipulator>().enabled = false;
    //        PlayerInstance.instance.deleteObj = this.gameObject;
    //        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
    //    }
    //}

    //public void ObjectBeingDelete() {
        //Debug.LogError("Signal Sent");
        //objManipulator.enabled = false;
        //PlayerInstance.instance.deleteObj = this;
        //ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(objData.obj, objData.name);
    //}
}
