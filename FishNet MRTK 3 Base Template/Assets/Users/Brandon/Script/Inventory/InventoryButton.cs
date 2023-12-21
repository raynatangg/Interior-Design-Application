using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryButton : MonoBehaviour {
    InventoryItem itemData;
    [SerializeField] GameObject buttonObj;
    [SerializeField] TMP_Text itemNameTextField, itemNameTextFieldPressed;
    [SerializeField] SpriteRenderer itemSpriteImage, itemSpriteImagePreseed;
    [SerializeField] TMP_Text itemAmountTextField, itemAmountTextFieldPressed;
    [SerializeField] Inventory inventoryScript;

    public void SpawnObject() {
        Inventory.instance.ActivationButtons(false);
        Inventory.instance.loadingPanel.SetActive(true);
        ServerBroadCasting.Instance.OnClientSpawn_Request(itemData.itemType, itemData.itemName);
        inventoryScript.ShowSplittedList();
    }

    public void AssignValue(InventoryItem itemData) {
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
        buttonObj.GetComponent<PressableButton>().enabled = isActive;
    }

    private void ShowUi() {
        itemNameTextField.text = itemData.itemName;
        itemNameTextFieldPressed.text = itemData.itemName;
        itemSpriteImage.sprite = itemData.itemSprite;
        itemSpriteImagePreseed.sprite = itemData.itemSprite;

        if (ServerBroadCasting.Instance.CurServerDataSetting == null || ServerBroadCasting.Instance.DefaultServerDataSetting == null) return;

        switch(itemData.itemType) {
            case SpawnObjIndex.chair:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.chairLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.chairLimit.ToString();
            itemAmountTextFieldPressed.text = ServerBroadCasting.Instance.CurServerDataSetting.chairLimit.ToString() + "/" + ServerBroadCasting.Instance.CurServerDataSetting.chairLimit.ToString();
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
