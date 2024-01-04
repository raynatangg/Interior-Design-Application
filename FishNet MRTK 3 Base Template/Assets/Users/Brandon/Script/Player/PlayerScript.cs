using FishNet;
using FishNet.Connection;
using FishNet.Object;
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
        foreach (PressableButton button in InventoryButtons) {
            button.OnClicked.AddListener(SpawnObject);
        }

        handMenu.OnFirstHandDetected.AddListener(delegate { OnOffPanel(handMenuContent); });
        handMenu.OnLastHandLost.AddListener(delegate { OnOffPanel(handMenuContent); });
        inventoryButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(inventoryContentPanel); });
        colorPalateButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(colorPalateContentPanel); });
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
        Inventory.instance.ActivationButtons(false);
        Inventory.instance.loadingPanel.SetActive(true);
        ServerBroadCasting.Instance.OnClientSpawn_Request(inventoryButtonScript[currentBtnIndex].itemData.obj, inventoryButtonScript[currentBtnIndex].itemData.name);
        inventoryPanel.ShowSplittedList();
    }

    [ServerRpc]
    public void SpawnObj(SpawnData_BC spawnData_BC) {
        //NetworkConnection id;
        //id.ClientId == OwnerId;
        //if (!base.IsOwner) return;
        if (spawnData_BC.networkConnection.ClientId != OwnerId) return;
        Inventory.instance.loadingPanel.SetActive(false);
        if (spawnData_BC.isSpawnable) {
            Model_SO obj = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.name == spawnData_BC.objName);
            //Vector3 playerPosition = transform.position;
            //Vector3 playerForward = transform.forward;
            //Vector3 spawnPosition = playerPosition + playerForward * 0.5f;
            GameObject spawnedObj = Instantiate(obj.prefabModel, new Vector3(0, 1.5f, 0), Quaternion.identity);
            SpawnedObjectScript objScript = spawnedObj.GetComponent<SpawnedObjectScript>();
            objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.objName == spawnData_BC.objName);
            spawnedObj.GetComponent<ColorAssigning>().newColor = obj.color;
            spawnedObj.GetComponent<TagAssigning>().newtext = obj.tag;
            spawnedObj.transform.name = spawnData_BC.objName + Random.Range(0, 100);
            ServerManager.Spawn(spawnedObj);
        } else {
            Inventory.instance.errorPanel.SetActive(true);
        }
    }
    #endregion

    //private void Delete() {
    //    if (currentState == TypeOfState.Deleting) {
    //        if (manipulationScript != null) {
    //            manipulationScript.enabled = true;
    //        }

    //        if (pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus)) {
    //            Vector3 handPosition = GetIndexTipPosition(pinching.leftHandTriggerStatus ? pinching.LeftHand : pinching.RightHand);

    //            RaycastHit hit;
    //            if (Physics.Raycast(handPosition, Vector3.forward, out hit)) {
    //                LineRenderer hitLineRenderer = hit.collider.GetComponent<LineRenderer>();
    //                if (hitLineRenderer != null) {
    //                    Destroy(hitLineRenderer.gameObject);
    //                }
    //            }
    //        }
    //    }
    //}
}
