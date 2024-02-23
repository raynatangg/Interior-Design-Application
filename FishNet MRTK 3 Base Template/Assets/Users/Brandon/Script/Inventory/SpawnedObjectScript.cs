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

    public GameObject deleteButton;
    private void Start() {
        objManipulator = gameObject.GetComponent<ObjectManipulator>();
    }

    #region Delete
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

    public void OnOffDeleteButton(bool state) {
        if(deleteButton != null) {
            deleteButton.SetActive(state);
        }
    }
    #endregion

    #region Assign Ownership
    public void GiveOwnerShip() {
        if(PlayerInstance.instance.playerScript.currentState == TypeOfState.Deleting) return;
        ServerRequestOwnership();
    }

    [ServerRpc]
    private void ServerRequestOwnership() {
        this.gameObject.GetComponent<NetworkObject>().GiveOwnership(PlayerInstance.instance.playerScript.GetComponent<NetworkObject>().Owner);
    }
    #endregion
}
