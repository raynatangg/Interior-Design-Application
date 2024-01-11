using FishNet.Object;
using MixedReality.Toolkit.UX;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryButton : MonoBehaviour {
    [Header("Item Data")]
    public Model_SO itemData;
    [Space(0.5f)]

    [Header("Button Settings")]
    public int buttonIndex;
    public PressableButton buttonObj;
    [Space(0.5f)]

    [Header("Text ")]
    [SerializeField] TMP_Text itemNameTextField;
    [SerializeField] TMP_Text itemAmountTextField;
    [Space(0.5f)]

    [Header("Player")]
    [SerializeField] PlayerScript playerScript;

    public void PreSpawning() {
        playerScript.currentBtnIndex = buttonIndex;
    }

    public void AssignValue(Model_SO itemData) {
        this.itemData = itemData;
        ShowUi();
    }

    public void ButtonActivation(Color color, bool isActive) {
        itemNameTextField.color = color;
        itemAmountTextField.color = color;
        buttonObj.enabled = isActive;
    }

    private void ShowUi() {
        itemNameTextField.text = itemData.objName;

        if (ServerBroadCasting.Instance.CurServerDataSetting == null || ServerBroadCasting.Instance.DefaultServerDataSetting == null) return;

        switch(itemData.obj) {
            case SpawnObjIndex.chair:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.chairLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.chairLimit.ToString();
            break;
            case SpawnObjIndex.sofa:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.sofaLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.sofaLimit.ToString();
            break;
            case SpawnObjIndex.table:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.tableLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.tableLimit.ToString();
            break;
            case SpawnObjIndex.ceilingFan:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.ceilingFanLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.ceilingFanLimit.ToString();
            break;
            case SpawnObjIndex.ceilingLamp:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.ceilingLampLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.ceilingLampLimit.ToString();
            break;
            case SpawnObjIndex.wallPhotoFrame:
            itemAmountTextField.text = ServerBroadCasting.Instance.CurServerDataSetting.wallPhotoFrameLimit.ToString() + "/" + ServerBroadCasting.Instance.DefaultServerDataSetting.wallPhotoFrameLimit.ToString();
            break;
        }
    }
}
