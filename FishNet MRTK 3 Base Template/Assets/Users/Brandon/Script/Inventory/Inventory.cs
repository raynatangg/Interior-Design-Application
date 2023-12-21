using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class InventoryItem {
    public string itemName;
    public Sprite itemSprite;
    public SpawnObjIndex itemType;
    public GameObject itemPrefab;
}

public class Inventory : BasePanel {
    public List<InventoryItem> spawnableItemList = new List<InventoryItem>();
    [SerializeField] int groupSize;
    [SerializeField] InventoryButton[] inventoryButtons;
    List<List<InventoryItem>> splittedSpawnableItems = new List<List<InventoryItem>>();
    int listIndex = 0;

    public GameObject loadingPanel, errorPanel;

    public static Inventory instance;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }

    private void Start() {
        splittedSpawnableItems = ListSplit(spawnableItemList);
        ServerBroadCasting.Instance.onClientReceiveCurData += ShowSplittedList;
    }

    #region Menu Panel

    public void SwitchPage(int value) {
        listIndex = CheckListValue(splittedSpawnableItems, listIndex, value);
        ShowSplittedList();
    }

    public void ShowSplittedList() {
        TurnOffAllItems();
        ShowItems(splittedSpawnableItems[listIndex]);
    }

    public void ActivationButtons(bool isActive) {
        //for (int i = 0; i < itemHolder.childCount; i++) {
        //    InventoryButton buttonParent = itemHolder.GetChild(i).GetComponent<InventoryButton>();
        //    PressableButton button = buttonParent.transform.GetChild(0).GetComponent<PressableButton>();
        //    button.enabled = isActive;
        //}

        for (int i = 0; i < inventoryButtons.Length; i++) {
            inventoryButtons[i].buttonObj.enabled = isActive;
        }
    }

    public List<InventoryItem> GetItemsByType(List<InventoryItem> itemsList, SpawnObjIndex itemTypeToFilter) {
        List<InventoryItem> itemsOfType = itemsList
            .Where(item => item.itemType == itemTypeToFilter)
            .ToList();

        return itemsOfType;
    }

    private void TurnOffAllItems() {
        //for (int i = 0; i < itemHolder.childCount; i++) {
        //    itemHolder.GetChild(i).GetComponent<InventoryButton>().ButtonActivation(Color.red, false);
        //    itemHolder.GetChild(i).gameObject.SetActive(false);
        //}
        for (int i = 0; i < inventoryButtons.Length; i++) {
            inventoryButtons[i].ButtonActivation(Color.red, false);
            inventoryButtons[i].gameObject.SetActive(false);
        }
    }

    private List<List<InventoryItem>> ListSplit(List<InventoryItem> itemList) {
        if (itemList.Count <= 0) return null;
        int numberOfGroups = itemList.Count / groupSize;
        List<List<InventoryItem>> itemsData = new List<List<InventoryItem>>();

        for (int i = 0; i < numberOfGroups; i++) {
            int startIndex = i * groupSize;
            List<InventoryItem> group = itemList.GetRange(startIndex, groupSize);
            itemsData.Add(group);
        }

        if (itemList.Count % groupSize != 0) {
            int startIndex = numberOfGroups * groupSize;
            int remainingItems = itemList.Count - startIndex;
            List<InventoryItem> remainingGroup = itemList.GetRange(startIndex, remainingItems);
            itemsData.Add(remainingGroup);
        }
        return itemsData;
    }

    private int CheckListValue(List<List<InventoryItem>> itemList, int itemIndex, int increamentalValue) {
        if (itemList.Count <= 0) { return -1; }
        itemIndex += increamentalValue;
        if (itemIndex >= itemList.Count) itemIndex = 0;
        if (itemIndex < 0) itemIndex = itemList.Count - 1;
        return itemIndex;
    }

    private void ShowItems(List<InventoryItem> itemList) {
        for (int i = 0; i < itemList.Count; i++) {
            inventoryButtons[i].AssignValue(itemList[i]);

            switch (itemList[i].itemType) {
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
