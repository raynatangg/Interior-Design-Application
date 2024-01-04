using FishNet;
using FishNet.Object;
using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;

public class PlayerScript : NetworkBehaviour {

    [SerializeField] PressableButton[] InventoryButtons;
    [SerializeField] InventoryButton[] inventoryButtonScript;
    public int currentBtnIndex = -1;
    [SerializeField] Inventory inventoryPanel;

    public override void OnStartClient() {
        base.OnStartClient();
        if (!base.IsOwner) {
            GetComponent<PlayerScript>().enabled = false;
            return;
        }

        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += SpawnObj;
        foreach (PressableButton button in InventoryButtons) {
            button.OnClicked.AddListener(SpawnObject);
        }
    }

    #region Spawn
    public void SpawnObject() {
        Inventory.instance.ActivationButtons(false);
        Inventory.instance.loadingPanel.SetActive(true);
        ServerBroadCasting.Instance.OnClientSpawn_Request(inventoryButtonScript[currentBtnIndex].itemData.obj, inventoryButtonScript[currentBtnIndex].itemData.name);
        inventoryPanel.ShowSplittedList();
    }

    [ServerRpc]
    public void SpawnObj(SpawnData_BC spawnData_BC) {
        Inventory.instance.loadingPanel.SetActive(false);
        if (spawnData_BC.isSpawnable) {
            Model_SO obj = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.name == spawnData_BC.objName);
            //ServerRPC_SpawnItem(obj, spawnData_BC.objName);
            Vector3 playerPosition = transform.position;
            Vector3 playerForward = transform.forward;
            Vector3 spawnPosition = playerPosition + playerForward * 0.5f;
            GameObject spawnedObj = Instantiate(obj.prefabModel, spawnPosition, Quaternion.identity);
            SpawnedObjectScript objScript = spawnedObj.GetComponent<SpawnedObjectScript>();
            objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.objName == spawnData_BC.objName);
            spawnedObj.GetComponent<ColorAssigning>().newColor = obj.color;
            spawnedObj.GetComponent<TagAssigning>().newtext = obj.tag;
            //InstanceFinder.ServerManager.Spawn(spawnedObj);
            ServerManager.Spawn(spawnedObj);
        } else {
            Inventory.instance.errorPanel.SetActive(true);
        }
    }

    //[ServerRpc(RequireOwnership = false)]
    //private void ServerRPC_SpawnItem(Model_SO _itemToSpawn, string objName) {
    //    Vector3 playerPosition = transform.position;
    //    Vector3 playerForward = transform.forward;
    //    Vector3 spawnPosition = playerPosition + playerForward * 0.5f;

    //    GameObject spawnedObj = Instantiate(_itemToSpawn.prefabModel, spawnPosition, Quaternion.identity);
    //    SpawnedObjectScript objScript = spawnedObj.GetComponent<SpawnedObjectScript>();
    //    objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.objName == objName);
    //    spawnedObj.GetComponent<ColorAssigning>().newColor = _itemToSpawn.color;
    //    spawnedObj.GetComponent<TagAssigning>().newtext = _itemToSpawn.tag;
    //    InstanceFinder.ServerManager.Spawn(spawnedObj);
    //}
    #endregion
}
