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
        if (itemData.itemPrefab == null) return;
        GameObject obj = Instantiate(itemData.itemPrefab, Camera.main.transform.position + new Vector3(0, 0, 5), Quaternion.identity);

        if (itemData.itemType == ItemType.Ceiling) {
            inventoryScript.ceilingItemAmount++;
        } else if (itemData.itemType == ItemType.Wall) {
            inventoryScript.wallItemAmount++;
        } else if (itemData.itemType == ItemType.Floor) {
            inventoryScript.floorItemAmount++;
        }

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
        
        switch(itemData.itemType) {
            case ItemType.Ceiling:
            itemAmountTextField.text = inventoryScript.ceilingItemAmount.ToString() + "/" + inventoryScript.ceilingMaxAmount.ToString();
            itemAmountTextFieldPressed.text = inventoryScript.ceilingItemAmount.ToString() + "/" + inventoryScript.ceilingMaxAmount.ToString();
            break;
            case ItemType.Wall:
            itemAmountTextField.text = inventoryScript.wallItemAmount.ToString() + "/" + inventoryScript.wallItemMaxAmount.ToString();
            itemAmountTextFieldPressed.text = inventoryScript.wallItemAmount.ToString() + "/" + inventoryScript.wallItemMaxAmount.ToString();
            break;
            case ItemType.Floor:
            itemAmountTextField.text = inventoryScript.floorItemAmount.ToString() + "/" + inventoryScript.floorItemMaxAmount.ToString();
            itemAmountTextFieldPressed.text = inventoryScript.floorItemAmount.ToString() + "/" + inventoryScript.floorItemMaxAmount.ToString();
            break;
        }
    }
}
