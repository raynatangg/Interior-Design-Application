using Dissonance;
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
    Default,
    Inventory,
    Drawing,
    Deleting
}


public class PlayerScript : NetworkBehaviour {
    public Transform InitialPos;
    public Transform CameraSpec;

    public GameObject AvatarModeling;

    public TypeOfState currentState;
    #region Hands
    GameObject leftHandClosePoint, leftHandFarPoint, rightHandClosePoint, rightHandFarPoint;
    #region Hand Menu Variables
    [Header("Hands Setting")]
    [SerializeField] HandConstraintPalmUp handMenu;
    [SerializeField] GameObject handMenuContent;
    [Space(0.5f)]
    #endregion
    #endregion
    #region Inventory Variables
    [Header("Inventory")]
    [SerializeField] PressableButton inventoryButtonOnHandMenu;
    [SerializeField] GameObject inventoryHighlight;
    [HideInInspector] public int currentBtnIndex = -1;
    [SerializeField] Inventory inventoryPanel;
    [Space(0.5f)]
    #endregion
    #region Color Palate Variables
    [Header("Color Palate")]
    [SerializeField] PressableButton colorPalateButtonOnHandMenu;
    [SerializeField] GameObject colorPalateContentPanel;
    [SerializeField] GameObject colorPalateHighlight;
    [Space(0.5f)]
    #endregion
    #region Delete Variables
    [Header("Delete")]
    [SerializeField] PinchTracker pinchTracker;
    [SerializeField] GameObject rayTarget;
    [SerializeField] SpawnedObjectScript deleteObj;
    [SerializeField] LayerMask deleteLayer;
    [SerializeField] GameObject deleteHighlight;

    [SerializeField] bool isDeleteSignalSent = false;
    #endregion
    [SerializeField] PressableButton quitButton;
    public Camera thirdPeronCamera;
    #region Khais Function
    public PlayerInfoClass myPlayerInfoClass;

    public void InitPlayerInfo() {
        myPlayerInfoClass.playerID = -1;
        myPlayerInfoClass.playerType = PlayerType.empty;
        myPlayerInfoClass.playerPos = -1;
    }
    public void SetPlayerInfo(PlayerInfoClass playerInfoClass) {
        myPlayerInfoClass.playerID = playerInfoClass.playerID;
        myPlayerInfoClass.playerType = playerInfoClass.playerType;
        myPlayerInfoClass.playerPos = playerInfoClass.playerPos;
    }

    public bool isSpectator;

    public void LocalSetPlayerInfo()
    {
        myPlayerInfoClass.playerID = GetPlayerID();
        //#if UNITY_EDITOR || UNITY_WSA
        if (isSpectator)
        {
            myPlayerInfoClass.playerType = PlayerType.coach;
            AvatarModeling.SetActive(false);
           // Vector3 localPosition = 
            CameraSpec.position = InitialPos.position;
            CameraSpec.rotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));
            GameObject go = GameObject.Find("CoachInitPos");
            gameObject.transform.localPosition = go.transform.localPosition;

        }
        else
        {
            myPlayerInfoClass.playerType = PlayerType.player;
        }
        Debug.LogWarning("Testing----------------------");
        ServerBroadCasting.Instance.OnClientSendPlayerListData(myPlayerInfoClass.playerID, myPlayerInfoClass.playerType);
//#elif UNITY_STANDALONE_WIN
        
//#endif
        //myPlayerInfoClass.playerPos = playerInfoClass.playerPos;
    }
    public PlayerInfoClass GetPlayerInfo() {
        return myPlayerInfoClass;
    }
    public int GetPlayerID() {
        return base.Owner.ClientId;
    }
#endregion

    public override void OnStartClient() {
        base.OnStartClient();
        if (!IsOwner) {
            GetComponent<PlayerScript>().enabled = false;
            return;
        }
        //InitPlayerInfo();
        LocalSetPlayerInfo();

        DissonanceComms = GameObject.Find("DissonanceSetup").GetComponent<DissonanceComms>();

        if (isSpectator) return;
        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += TurnOffLoadingPanel;
        //ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += DeleteSpawnedObj;

        foreach (InventoryButton button in inventoryPanel.inventoryButtons) {
            PressableButton mrtkButtonScript = button.buttonObj;
            mrtkButtonScript.OnClicked.AddListener(SpawnObject);
        }

        handMenu.OnFirstHandDetected.AddListener(delegate { OnOffPanel(handMenuContent); });
        handMenu.OnLastHandLost.AddListener(delegate { OnOffPanel(handMenuContent); });
        inventoryButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(inventoryPanel.inventoryContent, true, true); });
        colorPalateButtonOnHandMenu.OnClicked.AddListener(delegate { OnOffPanel(colorPalateContentPanel, true, true); });
        quitButton.OnClicked.AddListener(delegate { NetworkManager.ClientManager.StopConnection(); });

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
        GetRayTarget();
        //Delete();
        StealOwner();
        //if (deleteObj == null) {
        //    isDeleteSignalSent = false;
        //}
    }
#region Mic Control AKA Dissonance
    [SerializeField] DissonanceComms DissonanceComms;

    public void ToggleMuted(bool isMuted) {
        DissonanceComms.IsMuted = isMuted;
    }
#endregion
#region Panel Activation
    public void SwitchMode(int state) {
        if ((int)currentState == state) {
            currentState = TypeOfState.Default;
        } else {
            currentState = (TypeOfState)state;
        }

        if (currentState == TypeOfState.Default) {
            inventoryHighlight.SetActive(false);
            colorPalateHighlight.SetActive(false);
            deleteHighlight.SetActive(false);
        } else if (currentState == TypeOfState.Inventory) {
            inventoryHighlight.SetActive(true);
            colorPalateHighlight.SetActive(false);
            deleteHighlight.SetActive(false);
        } else if (currentState == TypeOfState.Drawing) {
            inventoryHighlight.SetActive(false);
            colorPalateHighlight.SetActive(true);
            deleteHighlight.SetActive(false);
        } else if (currentState == TypeOfState.Deleting) {
            inventoryHighlight.SetActive(false);
            colorPalateHighlight.SetActive(false);
            deleteHighlight.SetActive(true);
        }
    }

    public void OnOffPanel(GameObject panel, bool? wantFixPosition = false, bool? needRotate = false) {
        panel.SetActive(!panel.activeSelf);
        if (wantFixPosition == true) {
            Vector3 desiredPosition = Camera.main.transform.position + Camera.main.transform.forward * 0.5f;
            panel.transform.position = desiredPosition;
            if (needRotate == true) {
                Vector3 directionToCamera = Camera.main.transform.position - panel.transform.position;
                panel.transform.rotation = Quaternion.LookRotation(-directionToCamera);
            } else {
                panel.transform.LookAt(Camera.main.transform.position);
            }
        }
    }

#endregion
#region Spawn
    private void SpawnObject() {
        inventoryPanel.ActivationButtons(false);
        inventoryPanel.ActiveLoadingPanel(true);
        ServerBroadCasting.Instance.OnClientSpawn_Request(inventoryPanel.inventoryButtons[currentBtnIndex].itemData.obj, inventoryPanel.inventoryButtons[currentBtnIndex].itemData.name);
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
            Vector3 desiredPosition = Camera.main.transform.position + Camera.main.transform.forward * 1.5f;
            GameObject spawnedObj = Instantiate(obj.prefabModel, desiredPosition, Quaternion.identity);
            spawnedObj.GetComponent<ColorAssigning>().newColor = obj.color;
            spawnedObj.GetComponent<TagAssigning>().newtext = obj.tag;
            spawnedObj.transform.name = spawnData_BC.objName + Random.Range(0, 100);
            ServerManager.Spawn(spawnedObj);

        } else {
            inventoryPanel.errorPanel.SetActive(true);
        }
    }
#endregion
#region Delete Object
    //private void Delete() {
    //    if (currentState == TypeOfState.Deleting && !isDeleteSignalSent) {
    //        if (pinchTracker != null && (pinchTracker.leftHandTriggerStatus || pinchTracker.rightHandTriggerStatus)) {
    //            if (rayTarget != null) {
    //                Collider[] item = Physics.OverlapSphere(rayTarget.transform.position, 0.0001f, deleteLayer);
    //                //foreach(Collider collider in item) {
    //                deleteObj = item[0].gameObject.GetComponent<SpawnedObjectScript>();
    //                if (deleteObj && deleteObj.isReceivedDeleteOrder == false) {
    //                    deleteObj.isReceivedDeleteOrder = true;
    //                    isDeleteSignalSent = true;
    //                    //ObjectReceivedDeleteSignal();
    //                    ServerBroadCasting.Instance.OnClientSpawnObjectDelete_Request(deleteObj.objData.obj, deleteObj.objData.name);
    //                    deleteObj.GetComponent<ObjectManipulator>().enabled = false;
    //                    //StartCoroutine(StartDeleteCountdown());
    //                    //break;
    //                }
    //                //}
    //            }
    //        }
    //    }
    //}

    //IEnumerator StartDeleteCountdown() {
    //    yield return new WaitForSeconds(5);
    //    isDeleteSignalSent = false;
    //}

    //private void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
    //    if (deleteObj) {
    //        ServerRPC_DespawnItem(deleteObj.gameObject);
    //    };
    //    isDeleteSignalSent = false;
    //}

    //[ServerRpc(RequireOwnership = false)]
    //private void ServerRPC_DespawnItem(GameObject _itemToDespawn) {
    //    ServerManager.Despawn(_itemToDespawn);
    //}

    private void GetRayTarget() {
        if (pinchTracker.leftHandGotPinchData) {
            if (leftHandFarPoint.activeSelf == false) {
                rayTarget = leftHandClosePoint;
            } else {
                rayTarget = leftHandFarPoint;
            }
        } else if (pinchTracker.rightHandGotPinchData) {
            if (rightHandFarPoint.activeSelf == false) {
                rayTarget = rightHandClosePoint;
            } else {
                rayTarget = rightHandFarPoint;
            }
        }
    }
#endregion
#region StealOwnership
    private void StealOwner() {
        if (!base.IsOwner)
            return;
        if (pinchTracker != null && (pinchTracker.leftHandTriggerStatus || pinchTracker.rightHandTriggerStatus)) {
            if (rayTarget != null) {
                Collider[] item = Physics.OverlapSphere(rayTarget.transform.position, 0.01f, deleteLayer);
                foreach (Collider collider in item) {
                    NetworkObject nob = collider.gameObject.GetComponent<NetworkObject>();
                    if (nob != null && !nob.IsOwner) {
                        ServerRequestOwnership(nob);
                    }
                }
            }
        }
    }

    [ServerRpc]
    private void ServerRequestOwnership(NetworkObject nob) {
        nob.GiveOwnership(base.Owner);
    }
#endregion
}
