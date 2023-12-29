using FishNet;
using FishNet.Object;
using MixedReality.Toolkit.SpatialManipulation;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

[Serializable]
public class ObjClass {
    public GameObject obj;
    public bool active;
}

public class TemperoryScript : NetworkBehaviour {
    public static TemperoryScript instance;

    public GameObject deleteObj;

    public ObjClass[] objs;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }

        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += SpawnObj;
        ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += DeleteSpawnedObj;
    }


    #region Spawn
    // Will Need to Combine With Hari's Spawnning Function
    public void SpawnObj(SpawnData_BC spawnData_BC) {
        Inventory.instance.loadingPanel.SetActive(false);
        if (spawnData_BC.isSpawnable) {
            Model_SO obj = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.name == spawnData_BC.objName);
            //ServerRPC_SpawnItem(obj, spawnData_BC.objName);
            GameObject spawnedObject = SpawningObjects.Instance.SpawningObj(obj, obj.color, obj.tag);
            SpawnedObjectScript objScript = spawnedObject.GetComponent<SpawnedObjectScript>();
            objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.objName == obj.name);
            //objScript.name = objScript.objData.objName;
            InstanceFinder.ServerManager.Spawn(spawnedObject);
        } else {
            Inventory.instance.errorPanel.SetActive(true);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_SpawnItem(Model_SO _itemToSpawn, string objName) {
        GameObject spawnedObject = SpawningObjects.Instance.SpawningObj(_itemToSpawn, _itemToSpawn.color, _itemToSpawn.tag);
        SpawnedObjectScript objScript = spawnedObject.GetComponent<SpawnedObjectScript>();
        objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.objName == objName);
        //objScript.name = objScript.objData.objName;
        InstanceFinder.ServerManager.Spawn(spawnedObject);

        ObserversRPC_SpawnItem(spawnedObject);
    }

    [ObserversRpc]
    private void ObserversRPC_SpawnItem(GameObject _spawnedObject) {
        _spawnedObject.transform.localPosition = Camera.main.transform.position + new Vector3(0, 0, 5);
    }
    #endregion

    #region Delete
    public void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
        ServerRPC_DespawnItem(deleteObj);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_DespawnItem(GameObject _itemToDespawn) {
        InstanceFinder.ServerManager.Despawn(_itemToDespawn);
    }
    #endregion

    #region Activation when server start/client join
    public override void OnStartServer() {
        base.OnStartServer();
        ActiveObjs();
    }

    public override void OnStartClient() {
        base.OnStartClient();
        ActiveObjs();
    }

    private void ActiveObjs() {
        foreach (ObjClass obj in objs) {
            obj.obj.SetActive(obj.active);
        }
    }
    #endregion
}
