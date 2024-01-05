using FishNet;
using FishNet.Connection;
using FishNet.Object;
using MixedReality.Toolkit.Input;
using MixedReality.Toolkit.SpatialManipulation;
using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public enum TypeOfState {
    Drawing,
    Default,
    Deleting
}

public class PlayerScript : NetworkBehaviour {
    [SerializeField] Transform spawnPoint;

    #region Delete Variables
    [SerializeField] PinchTest pinching;
    private Transform indexFinger;
    public GameObject deleteObj;
    #endregion

    #region Hand Menu Variables
    [SerializeField] HandConstraintPalmUp handMenu;
    [SerializeField] GameObject handMenuContent;
    #endregion

    #region Inventory Variables
    [SerializeField] PressableButton inventoryButtonOnHandMenu;
    [SerializeField] GameObject inventoryContentPanel;

    [SerializeField] PressableButton[] InventoryButtons;
    [SerializeField] InventoryButton[] inventoryButtonScript;
    public int currentBtnIndex = -1;
    [SerializeField] Inventory inventoryPanel;
    #endregion

    #region Color Palate Variables
    [SerializeField] PressableButton colorPalateButtonOnHandMenu;
    [SerializeField] GameObject colorPalateContentPanel;
    #endregion

    public TypeOfState currentState;

    public override void OnStartClient() {
        base.OnStartClient();
        if (!IsOwner) {
            GetComponent<PlayerScript>().enabled = false;
            return;
        }

        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += SpawnObj;
        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += TurnOffLoadingPanel;
        ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += DeleteSpawnedObj;

        foreach (PressableButton button in InventoryButtons) {
            button.OnClicked.AddListener(SpawnObject);
        }

        handMenu.OnFirstHandDetected.AddListener(delegate { OnOffPanel(handMenuContent); });
        handMenu.OnLastHandLost.AddListener(delegate { OnOffPanel(handMenuContent); });
        inventoryButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(inventoryContentPanel); });
        colorPalateButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(colorPalateContentPanel); });
    }

    void Update() {
        Delete();
    }

    public void SwitchMode(int state) {
        switch (state) {
            case 1: currentState = TypeOfState.Drawing; break;
            case 0: currentState = TypeOfState.Default; break;
            case 2: currentState = TypeOfState.Deleting; break;
        }
    }

    #region Panel Activation
    public void OnOffPanel(GameObject panel) {
        panel.SetActive(!panel.activeSelf);
    }

    #endregion

    #region Spawn
    public void SpawnObject() {
        inventoryPanel.ActivationButtons(false);
        inventoryPanel.ActiveLoadingPanel(true);
        ServerBroadCasting.Instance.OnClientSpawn_Request(inventoryButtonScript[currentBtnIndex].itemData.obj, inventoryButtonScript[currentBtnIndex].itemData.name);
        inventoryPanel.ShowSplittedList();
    }

    private void TurnOffLoadingPanel(SpawnData_BC spawnData_BC) {
        inventoryPanel.ActiveLoadingPanel(false);
    }

    [ServerRpc]
    public void SpawnObj(SpawnData_BC spawnData_BC) {
        if (spawnData_BC.networkConnection.ClientId != OwnerId) return;
        
        if (spawnData_BC.isSpawnable) {
            Model_SO obj = inventoryPanel.spawnableItemList.FirstOrDefault(item => item.name == spawnData_BC.objName);
            GameObject spawnedObj = Instantiate(obj.prefabModel, spawnPoint.position, Quaternion.identity);
            SpawnedObjectScript objScript = spawnedObj.GetComponent<SpawnedObjectScript>();
            objScript.objData = inventoryPanel.spawnableItemList.FirstOrDefault(item => item.objName == spawnData_BC.objName);
            spawnedObj.GetComponent<ColorAssigning>().newColor = obj.color;
            spawnedObj.GetComponent<TagAssigning>().newtext = obj.tag;
            spawnedObj.transform.name = spawnData_BC.objName + Random.Range(0, 100);
            ServerManager.Spawn(spawnedObj);
            UpdateSpawnObjectPos(spawnedObj, spawnPoint.position);
            
        } else {
            inventoryPanel.errorPanel.SetActive(true);
        }
    }

    [ObserversRpc]
    private void UpdateSpawnObjectPos(GameObject obj, Vector3 position) {
        obj.transform.localPosition = position;
    }
    #endregion

    #region Delete Object
    private void Delete() {
        if (currentState == TypeOfState.Deleting) {

            if (pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus)) {
                //Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);

                //RaycastHit hit;
                //if (Physics.Raycast(handPosition, Vector3.forward, out hit)) {
                //    SpawnedObjectScript obj = hit.collider.GetComponent<SpawnedObjectScript>();
                //    deleteObj = obj.gameObject;
                //    if(obj != null) {
                //        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(obj.objData.obj, "");
                //    }
                //}
            }
        }
    }

    private void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
        ServerRPC_DespawnItem(deleteObj);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_DespawnItem(GameObject _itemToDespawn) {
        ServerManager.Despawn(_itemToDespawn);
        Destroy(_itemToDespawn);
    }

    //private bool GetIndexTipPosition(ArticulatedHandController handController) {
    //    //indexFinger = handController.transform.Find("NearInteractionModeDetector");

    //    //if (indexFinger != null) {
    //    //    return indexFinger.position;
    //    //}
    //    //return handController.transform.position;
    //    return handController.gotPinchData;
    //}
    #endregion
}
