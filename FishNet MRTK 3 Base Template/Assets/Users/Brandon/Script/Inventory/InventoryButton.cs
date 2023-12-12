using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryButton : MonoBehaviour {
    [SerializeField] TMP_Text itemNameTextField;
    [SerializeField] TMP_Text itemNameTextFieldPressed;
    [SerializeField] SpriteRenderer itemSpriteImage;
    [SerializeField] SpriteRenderer itemSpriteImagePreseed;
    [SerializeField] TMP_Text itemAmountTextField;
    [SerializeField] TMP_Text itemAmountTextFieldPressed;
    //[SerializeField] Color buttonOriginalColor, buttonDisabledColor;

    [SerializeField] Inventory inventoryScript;

    GameObject spawnObject;

    public void SpawnObject() {
        if (spawnObject == null) return;
        Instantiate(spawnObject, Camera.main.transform.position + new Vector3(0, 0, 5), Quaternion.identity);
    }

    public void AssignValue(string itemName, Sprite itemSprite, string itemAmount, GameObject spawnObject) {
        if (itemName != string.Empty) itemNameTextField.text = itemName;
        if (itemName != string.Empty) itemNameTextFieldPressed.text = itemName;
        if (itemSprite) itemSpriteImage.sprite = itemSprite;
        if (itemSprite) itemSpriteImagePreseed.sprite = itemSprite;
        if (itemAmount != string.Empty) itemAmountTextField.text = itemAmount;
        if (itemAmount != string.Empty) itemAmountTextFieldPressed.text = itemAmount;
        if (spawnObject) this.spawnObject = spawnObject;
    }
}
