using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

[Serializable]
public enum ItemType {
    Ceiling,
    Wall,
    Floor
}

public interface IInventoryItem {
    string GetItemName();
    Sprite GetItemSprite();
    string GetItemAmount();
    ItemType GetItemType();
    GameObject GetGameObject();
}

[Serializable]
public class InventoryItem : IInventoryItem {
    [SerializeField] string itemName;
    public string GetItemName() { return itemName; }

    [SerializeField] Sprite itemSprite;
    public Sprite GetItemSprite() { return itemSprite; }

    [SerializeField] string itemAmount;
    public string GetItemAmount() {  return itemAmount; }

    [SerializeField] ItemType itemType;
    public ItemType GetItemType() {  return itemType; }

    [SerializeField] GameObject itemPrefab;
    public GameObject GetGameObject() {  return itemPrefab; }
}

public class Inventory : BasePanel {
    [SerializeField] List<InventoryItem> spawnableItemList = new List<InventoryItem>();
    //public List<InventoryItem> spawnedItemList = new List<InventoryItem>();

    [SerializeField] int groupSize;
    [SerializeField] Transform itemHolder;

    List<List<InventoryItem>> splittedSpawnableItems = new List<List<InventoryItem>>();
    //List<List<InventoryItem>> splittedSpawnableItemsCeiling = new List<List<InventoryItem>>();
    //List<List<InventoryItem>> splittedSpawnableItemsWall = new List<List<InventoryItem>>();
    //List<List<InventoryItem>> splittedSpawnableItemsFloor = new List<List<InventoryItem>>();

    int listIndex = 0;

    private void Start() {
        ShowSplittedList();
    }

    #region Menu Panel

    //public List<InventoryItem> SeparateByItemType(ItemType itemType) {
    //    List<InventoryItem> itemsOfType = spawnableItemList.Where(item => item.GetItemType() == itemType).ToList();

    //    return itemsOfType;
    //}

    public void SwitchPage(int value) {
        listIndex = CheckListValue(splittedSpawnableItems, listIndex, value);
        ShowItems(splittedSpawnableItems[listIndex]);
    }

    private void ShowSplittedList() {
        splittedSpawnableItems = ListSplit(spawnableItemList);
        ShowItems(splittedSpawnableItems[listIndex]);
    }

    private void TurnOffAllItems() {
        for (int i = 0; i < itemHolder.childCount; i++) {
            itemHolder.GetChild(i).gameObject.SetActive(false);
        }
    }

    private List<List<T>> ListSplit<T>(List<T> itemList) {
        if (itemList.Count <= 0) return null;
        int numberOfGroups = itemList.Count / groupSize;
        List<List<T>> itemsData = new List<List<T>>();

        for (int i = 0; i < numberOfGroups; i++) {
            int startIndex = i * groupSize;
            List<T> group = itemList.GetRange(startIndex, groupSize);
            itemsData.Add(group);
        }

        if (itemList.Count % groupSize != 0) {
            int startIndex = numberOfGroups * groupSize;
            int remainingItems = itemList.Count - startIndex;
            List<T> remainingGroup = itemList.GetRange(startIndex, remainingItems);
            itemsData.Add(remainingGroup);
        }
        return itemsData;
    }

    private int CheckListValue<T>(List<T> itemList, int itemIndex, int increamentalValue) {
        if (itemList.Count <= 0) { return -1; }
        itemIndex += increamentalValue;
        if (itemIndex >= itemList.Count) itemIndex = 0;
        if (itemIndex < 0) itemIndex = itemList.Count - 1;
        return itemIndex;
    }

    private void ShowItems<T>(List<T> itemList) where T : IInventoryItem {
        for (int i = 0; i < itemList.Count; i++) {
            InventoryButton item = itemHolder.GetChild(i).GetComponent<InventoryButton>();
            item.AssignValue(
                itemList[i].GetItemName(),
                itemList[i].GetItemSprite(),
                itemList[i].GetItemAmount().ToString(),
                itemList[i].GetGameObject());
        }
    }
    #endregion
}
