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
            GameObject obj = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == spawnData_BC.objName).itemPrefab;
            ServerRPC_SpawnItem(obj, spawnData_BC.objName);
            //GameObject obj = Instantiate(Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == spawnData_BC.objName).itemPrefab, Camera.main.transform.position + new Vector3(0, 0, 5), Quaternion.identity);
            //SpawnedObjectScript objScript = obj.GetComponent<SpawnedObjectScript>();
            //objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == spawnData_BC.objName);
            //obj.name = spawnData_BC.objName;
            //obj.SetActive(true);
        } else {
            Inventory.instance.errorPanel.SetActive(true);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_SpawnItem(GameObject _itemToSpawn, string objName) {
        GameObject spawnedObject = Instantiate(_itemToSpawn, Camera.main.transform.position + new Vector3(0, 0, 5), Quaternion.identity);
        SpawnedObjectScript objScript = spawnedObject.GetComponent<SpawnedObjectScript>();
        objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == objName);
        objScript.name = objScript.objData.itemName;
        InstanceFinder.ServerManager.Spawn(spawnedObject);

        ObserversRPC_SpawnItem(spawnedObject);
    }

    [ObserversRpc]
    private void ObserversRPC_SpawnItem(GameObject _spawnedObject) {
        _spawnedObject.transform.localPosition = Camera.main.transform.position + new Vector3(0, 0, 5);

        // If local user is currently in Select or Delete mode, other users spawning prefab objects from Library panel will have the spawned item's Collider and BoundsControl enabled
        //if (isSelectOrDelete) {
        //    _spawnedObject.GetComponent<Collider>().enabled = isSelectOrDelete;
        //    _spawnedObject.GetComponent<BoundsControl>().enabled = isSelectOrDelete;
        //}

        //canSpawn = false;
        //StartCoroutine(SpawnDelayTimer());
    }
    #endregion

    #region Delete
    public void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
        ServerRPC_DespawnItem(deleteObj);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_DespawnItem(GameObject _itemToDespawn) {
        //ObserversRPC_DespawnItem(_itemToDespawn);
        ////libraryObjectsInScene.Remove(_itemToDespawn);
        //serverSpawnedLibraryObjects.Remove(_itemToDespawn);

        InstanceFinder.ServerManager.Despawn(_itemToDespawn);
    }

    //[ObserversRpc]
    //private void ObserversRPC_DespawnItem(GameObject _itemToDespawn) {
    //    libraryObjectsInScene.Remove(_itemToDespawn);
    //}
    #endregion

    public bool ValidateIPAddress(string ipAddress) {
        // Regular expression pattern for IPv4 address
        string pattern = @"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";

        // Regular expression options for case insensitive matching
        RegexOptions options = RegexOptions.IgnoreCase;

        // Check if the IP address matches the pattern
        bool isValidIP = Regex.IsMatch(ipAddress, pattern, options);

        return isValidIP;
    }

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
