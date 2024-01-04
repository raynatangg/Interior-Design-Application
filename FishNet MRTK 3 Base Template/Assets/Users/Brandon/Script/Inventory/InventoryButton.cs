using FishNet.Object;
using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryButton : MonoBehaviour {
    public Model_SO itemData;
    public int buttonIndex;
    public PressableButton buttonObj;
    [SerializeField] TMP_Text itemNameTextField, itemNameTextFieldPressed;
    [SerializeField] SpriteRenderer itemSpriteImage, itemSpriteImagePreseed;
    [SerializeField] TMP_Text itemAmountTextField, itemAmountTextFieldPressed;
    //[SerializeField] Inventory inventoryScript;
    [SerializeField] PlayerScript playerScript;

    //public void SpawnObject() {
    //    if (!IsOwner) return;
    //    Inventory.instance.ActivationButtons(false);
    //    Inventory.instance.loadingPanel.SetActive(true);
    //    ServerBroadCasting.Instance.OnClientSpawn_Request(itemData.obj, itemData.name);
    //    inventoryScript.ShowSplittedList();
    //}

    public void PreSpawning() {
        playerScript.currentBtnIndex = buttonIndex;
    }

    public void AssignValue(Model_SO itemData) {
        this.itemData = itemData;
        ShowUi();
    }

    public void ButtonActivation(Color color, bool isActive) {
        itemNameTextField.color = color;
        itemNameTextFieldPressed.color = color;
        itemSpriteImage.color = color;
        itemSpriteImagePreseed.color = color;
        itemAmountTextField.color = color;
        itemAmountTextFieldPressed.color = color;
        buttonObj.enabled = isActive;
    }

    private void ShowUi() {
        itemNameTextField.text = itemData.objName;
        itemNameTextFieldPressed.text = itemData.objName;

        if (ServerBroadCasting.Instance.CurServerDataSetting == null || ServerBroadCasting.Instance.DefaultServerDataSetting == null) return;

        switch(itemData.obj) {
            case SpawnObjIndex.chair:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.chairLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.chairLimit.ToString();
            itemAmountTextFieldPressed.text = ServerBroadCasting.Instance.CurServerDataSetting.chairLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.chairLimit.ToString();
            break;
            case SpawnObjIndex.sofa:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.sofaLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.sofaLimit.ToString();
            itemAmountTextFieldPressed.text = ServerBroadCasting.Instance.CurServerDataSetting.sofaLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.sofaLimit.ToString();
            break;
            case SpawnObjIndex.table:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.tableLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.tableLimit.ToString();
            itemAmountTextFieldPressed.text = ServerBroadCasting.Instance.CurServerDataSetting.tableLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.tableLimit.ToString();
            break;
            case SpawnObjIndex.ceilingFan:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.ceilingFanLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.ceilingFanLimit.ToString();
            itemAmountTextFieldPressed.text = ServerBroadCasting.Instance.CurServerDataSetting.ceilingFanLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.ceilingFanLimit.ToString();
            break;
            case SpawnObjIndex.ceilingLamp:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.ceilingLampLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.ceilingLampLimit.ToString();
            itemAmountTextFieldPressed.text = ServerBroadCasting.Instance.CurServerDataSetting.ceilingLampLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.ceilingLampLimit.ToString();
            break;
            case SpawnObjIndex.wallPhotoFrame:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.wallPhotoFrameLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.wallPhotoFrameLimit.ToString();
            itemAmountTextFieldPressed.text = ServerBroadCasting.Instance.CurServerDataSetting.wallPhotoFrameLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.wallPhotoFrameLimit.ToString();
            break;
        }
    }
}
