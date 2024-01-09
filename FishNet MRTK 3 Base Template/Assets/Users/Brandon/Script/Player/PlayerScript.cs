using FishNet;
using FishNet.Connection;
using FishNet.Object;
using MixedReality.Toolkit;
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
using UnityEngine.XR;
using Random = UnityEngine.Random;

[Serializable]
public enum TypeOfState {
    Drawing,
    Default,
    Deleting
}

public class PlayerScript : NetworkBehaviour {
    [SerializeField] Transform spawnPoint;

    #region Hands
    [SerializeField] private GameObject leftHandClosePoint, leftHandFarPoint, rightHandClosePoint, rightHandFarPoint;
    #endregion

    #region Delete Variables
    [SerializeField] PinchTest pinching;
    [SerializeField] private GameObject rayTarget;
    public SpawnedObjectScript deleteObj;
    [SerializeField] LayerMask deleteLayer;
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

        //ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += SpawnObj;
        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += TurnOffLoadingPanel;
        ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += DeleteSpawnedObj;

        foreach (PressableButton button in InventoryButtons) {
            button.OnClicked.AddListener(SpawnObject);
        }

        handMenu.OnFirstHandDetected.AddListener(delegate { OnOffPanel(handMenuContent); });
        handMenu.OnLastHandLost.AddListener(delegate { OnOffPanel(handMenuContent); });
        inventoryButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(inventoryContentPanel); });
        colorPalateButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(colorPalateContentPanel); });

        GameObject rightHand = GameObject.Find("MRTK RightHand Controller");
        GameObject rightHandIndexTipPokeInteractor = rightHand.transform.Find("IndexTip PokeInteractor").gameObject;
        GameObject rightHandIndexTipPokeInteractorPokeReticle = rightHandIndexTipPokeInteractor.transform.Find("PokeReticle").gameObject;
        rightHandClosePoint = rightHandIndexTipPokeInteractorPokeReticle.transform.Find("RingVisual").gameObject;

        GameObject rightHandFarRay = rightHand.transform.Find("Far Ray").gameObject;
        GameObject rightHandFarRayRayReticle = rightHandFarRay.transform.Find("RayReticle").gameObject;
        rightHandFarPoint = rightHandFarRayRayReticle.transform.Find("RingVisual").gameObject;

        GameObject leftHand = GameObject.Find("MRTK LeftHand Controller");
        GameObject leftHandIndexTipPokeInteractor = leftHand.transform.Find("IndexTip PokeInteractor").gameObject;
        GameObject leftHandIndexTipPokeInteractorPokeReticle = leftHandIndexTipPokeInteractor.transform.Find("PokeReticle").gameObject;
        leftHandClosePoint = leftHandIndexTipPokeInteractorPokeReticle.transform.Find("RingVisual").gameObject;

        GameObject leftHandFarRay = leftHand.transform.Find("Far Ray").gameObject;
        GameObject leftHandFarRayRayReticle = leftHandFarRay.transform.Find("RayReticle").gameObject;
        leftHandFarPoint = leftHandFarRayRayReticle.transform.Find("RingVisual").gameObject;
    }

    void Update() {
        GetIndexTipPosition();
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
        SpawnObj(spawnData_BC);
    }

    [ServerRpc]
    public void SpawnObj(SpawnData_BC spawnData_BC) {
        if (spawnData_BC.networkConnection.ClientId != OwnerId) return;
        
        if (spawnData_BC.isSpawnable) {
            Model_SO obj = inventoryPanel.spawnableItemList.FirstOrDefault(item => item.name == spawnData_BC.objName);
            //GameObject spawnedObj = Instantiate(obj.prefabModel, spawnPoint.position, Quaternion.identity);
            GameObject spawnedObj = Instantiate(obj.prefabModel, new Vector3(0, 1.5f, 0), Quaternion.identity);
            //SpawnedObjectScript objScript = spawnedObj.GetComponent<SpawnedObjectScript>();
            //objScript.objData = obj;
            spawnedObj.GetComponent<ColorAssigning>().newColor = obj.color;
            spawnedObj.GetComponent<TagAssigning>().newtext = obj.tag;
            spawnedObj.transform.name = spawnData_BC.objName + Random.Range(0, 100);
            ServerManager.Spawn(spawnedObj);
            //UpdateSpawnObjectPos(spawnedObj, spawnPoint.position);
            
        } else {
            inventoryPanel.errorPanel.SetActive(true);
        }
    }

    //[ObserversRpc]
    //private void UpdateSpawnObjectPos(GameObject obj, Vector3 position) {
    //    obj.transform.localPosition = position;
    //}
    #endregion

    #region Delete Object
    private void Delete() {
        if (currentState == TypeOfState.Deleting) {
            
            if (pinching != null && (pinching.leftHandTriggerStatus || pinching.rightHandTriggerStatus)) {
                if (rayTarget != null) {
                    Collider[] item = Physics.OverlapSphere(rayTarget.transform.position, 0.01f, deleteLayer);
                    foreach(Collider collider in item) {
                        deleteObj = collider.gameObject.GetComponent<SpawnedObjectScript>();
                        ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(deleteObj.objData.obj, deleteObj.objData.name);
                    }
                }
            }
        }
    }

    private void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
        if(deleteObj) ServerRPC_DespawnItem(deleteObj.gameObject);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerRPC_DespawnItem(GameObject _itemToDespawn) {
        ServerManager.Despawn(_itemToDespawn);
    }

    private GameObject GetIndexTipPosition() {

        bool leftHandGotPinchData = XRSubsystemHelpers.HandsAggregator.TryGetPinchProgress(
                    XRNode.LeftHand,
                    out bool isLeftPinchReady,
                    out bool isLeftPinching,
                    out float leftpinchAmount
                );
        bool rightHandGotPinchData = XRSubsystemHelpers.HandsAggregator.TryGetPinchProgress(
                    XRNode.RightHand,
                    out bool isRightPinchReady,
                    out bool isRightPinching,
                    out float rightPinchAmount
                );

        if (leftHandGotPinchData) {
            if (leftHandFarPoint.activeSelf == false) {
                rayTarget = leftHandClosePoint;
            } else {
                rayTarget = leftHandFarPoint;
            }
        }else if (rightHandGotPinchData) {
            if(rightHandFarPoint.activeSelf == false) {
                rayTarget = rightHandClosePoint;
            } else {
                rayTarget = rightHandFarPoint;
            }
        }
        return rayTarget;
    }
    #endregion
}
