using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Inventory : MonoBehaviour {
    [Header("Content Object")]
    public GameObject inventoryContent;
    [Space(0.5f)]

    [Header("Items List")]
    public List<Model_SO> spawnableItemList = new List<Model_SO>(); 
    [Space(0.5f)] 
    

    [Header("Spawn Buttons")]
    public InventoryButton[] inventoryButtons;
    [Space(0.5f)]

    List<List<Model_SO>> splittedSpawnableItems = new List<List<Model_SO>>();
    int listIndex = 0;

    [Header("Pop Up")]
    public GameObject loadingPanel, errorPanel;

    private void Start() {
        splittedSpawnableItems = ListSplit(spawnableItemList);
        ServerBroadCasting.Instance.onClientReceiveCurData += ShowSplittedList;
        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += UpdateAllUsersSpawned;
        ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += UpdateAllUsersDeleted;
    }

    #region Menu Panel

    public void ActiveLoadingPanel(bool isActive) {
        loadingPanel.SetActive(isActive);
    }

    public void SwitchPage(int value) {
        listIndex = CheckListValue(splittedSpawnableItems, listIndex, value);
        ShowSplittedList();
    }

    private void ShowSplittedList() {
        TurnOffAllItems();
        ShowItems(splittedSpawnableItems[listIndex]);
    }

    private void UpdateAllUsersDeleted(SpawnDeleteData_BC spawnData_BC) {
        Debug.Log("Fan Current Amount: " + ServerBroadCasting.Instance.CurServerDataSetting.ceilingFanLimit);
        ShowSplittedList();
        Debug.Log("Fan Current Amount: " + ServerBroadCasting.Instance.CurServerDataSetting.ceilingFanLimit);
    }

    private void UpdateAllUsersSpawned(SpawnData_BC spawnData_BC) {
        ShowSplittedList();
    }

    public void ActivationButtons(bool isActive) {
        for (int i = 0; i < inventoryButtons.Length; i++) {
            inventoryButtons[i].buttonObj.enabled = isActive;
        }
    }

    public List<Model_SO> GetItemsByType(List<Model_SO> itemsList, SpawnObjIndex itemTypeToFilter) {
        List<Model_SO> itemsOfType = itemsList
            .Where(item => item.obj == itemTypeToFilter)
            .ToList();

        return itemsOfType;
    }

    private void TurnOffAllItems() {
        for (int i = 0; i < inventoryButtons.Length; i++) {
            inventoryButtons[i].ButtonActivation(Color.red, false);
            inventoryButtons[i].gameObject.SetActive(false);
        }
    }

    private List<List<Model_SO>> ListSplit(List<Model_SO> itemList) {
        if (itemList.Count <= 0) return null;
        int numberOfGroups = itemList.Count / inventoryButtons.Length;
        List<List<Model_SO>> itemsData = new List<List<Model_SO>>();

        for (int i = 0; i < numberOfGroups; i++) {
            int startIndex = i * inventoryButtons.Length;
            List<Model_SO> group = itemList.GetRange(startIndex, inventoryButtons.Length);
            itemsData.Add(group);
        }

        if (itemList.Count % inventoryButtons.Length != 0) {
            int startIndex = numberOfGroups * inventoryButtons.Length;
            int remainingItems = itemList.Count - startIndex;
            List<Model_SO> remainingGroup = itemList.GetRange(startIndex, remainingItems);
            itemsData.Add(remainingGroup);
        }
        return itemsData;
    }

    private int CheckListValue(List<List<Model_SO>> itemList, int itemIndex, int increamentalValue) {
        if (itemList.Count <= 0) { return -1; }
        itemIndex += increamentalValue;
        if (itemIndex >= itemList.Count) itemIndex = 0;
        if (itemIndex < 0) itemIndex = itemList.Count - 1;
        return itemIndex;
    }

    private void ShowItems(List<Model_SO> itemList) {
        for (int i = 0; i < itemList.Count; i++) {
            inventoryButtons[i].AssignValue(itemList[i]);

            switch (itemList[i].obj) {
                case SpawnObjIndex.chair:
                ItemAmountCheck(ServerBroadCasting.Instance.CurServerDataSetting.chairLimit, inventoryButtons[i]); break;
                case SpawnObjIndex.sofa:
                ItemAmountCheck(ServerBroadCasting.Instance.CurServerDataSetting.sofaLimit, inventoryButtons[i]); break;
                case SpawnObjIndex.table:
                ItemAmountCheck(ServerBroadCasting.Instance.CurServerDataSetting.tableLimit, inventoryButtons[i]); break;
                case SpawnObjIndex.ceilingFan:
                ItemAmountCheck(ServerBroadCasting.Instance.CurServerDataSetting.ceilingFanLimit, inventoryButtons[i]); break;
                case SpawnObjIndex.ceilingLamp:
                ItemAmountCheck(ServerBroadCasting.Instance.CurServerDataSetting.ceilingLampLimit, inventoryButtons[i]); break;
                case SpawnObjIndex.wallPhotoFrame:
                ItemAmountCheck(ServerBroadCasting.Instance.CurServerDataSetting.wallPhotoFrameLimit, inventoryButtons[i]); break;
            }
            inventoryButtons[i].gameObject.SetActive(true);
        }
    }

    private void ItemAmountCheck(int currentAmount, InventoryButton item) {
        if (currentAmount <= 0) {
            item.ButtonActivation(Color.red, false);
        } else {
            item.ButtonActivation(Color.green, true);
        }
    }
    #endregion
}
