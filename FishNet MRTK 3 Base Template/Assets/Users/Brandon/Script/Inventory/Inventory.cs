using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
//using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;
//using static UnityEditor.Progress;

[Serializable]
public enum ItemType {
    Ceiling,
    Wall,
    Floor
}

[Serializable]
public class InventoryItem {
    public string itemName;
    public Sprite itemSprite;
    public ItemType itemType;
    public GameObject itemPrefab;
}

public class Inventory : BasePanel {
    [SerializeField] List<InventoryItem> spawnableItemList = new List<InventoryItem>();
    [SerializeField] int groupSize;
    [SerializeField] Transform itemHolder;
    List<List<InventoryItem>> splittedSpawnableItems = new List<List<InventoryItem>>();
    int listIndex = 0;
    public int ceilingItemAmount, 
        ceilingMaxAmount = 3, 
        wallItemAmount, 
        wallItemMaxAmount = 3, 
        floorItemAmount, 
        floorItemMaxAmount = 3;

    private void Start() {
        splittedSpawnableItems = ListSplit(spawnableItemList);
        ShowSplittedList();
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

    public List<InventoryItem> GetItemsByType(List<InventoryItem> itemsList, ItemType itemTypeToFilter) {
        List<InventoryItem> itemsOfType = itemsList
            .Where(item => item.itemType == itemTypeToFilter)
            .ToList();

        return itemsOfType;
    }

    private void TurnOffAllItems() {
        for (int i = 0; i < itemHolder.childCount; i++) {
            itemHolder.GetChild(i).GetComponent<InventoryButton>().ButtonActivation(Color.red, false);
            itemHolder.GetChild(i).gameObject.SetActive(false);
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
            InventoryButton item = itemHolder.GetChild(i).GetComponent<InventoryButton>();
            item.AssignValue(itemList[i]);
            if (itemList[i].itemType == ItemType.Ceiling) {
                ItemAmountCheck(ceilingItemAmount, ceilingMaxAmount, item);
            }else if(itemList[i].itemType == ItemType.Wall) {
                ItemAmountCheck(wallItemAmount, wallItemMaxAmount, item);
            } else if(itemList[i].itemType == ItemType.Floor) {
                ItemAmountCheck(floorItemAmount, floorItemMaxAmount, item);
            }
            item.gameObject.SetActive(true);
        }
    }

    private void ItemAmountCheck(int currentAmount, int maxAmount, InventoryButton item) {
        if (currentAmount >= maxAmount) {
            item.ButtonActivation(Color.red, false);
        } else {
            item.ButtonActivation(Color.green, true);
        }
    }
    #endregion
}
