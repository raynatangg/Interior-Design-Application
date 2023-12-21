using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public class TemperoryScript : MonoBehaviour
{
    public static TemperoryScript instance;

    public GameObject deleteObj;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }

    // Will Need to Combine With Hari's Spawnning Function
    public void SpawnObj(string objName,bool isSpawnable) {
        Inventory.instance.loadingPanel.SetActive(false);
        if (isSpawnable) {
            GameObject obj = Instantiate(Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == objName).itemPrefab, Camera.main.transform.position + new Vector3(0, 0, 5), Quaternion.identity);
            SpawnedObjectScript objScript = obj.GetComponent<SpawnedObjectScript>();
            objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == objName);
            obj.name = objName;
        } else {
            Inventory.instance.errorPanel.SetActive(true);
        }
    }

    public void DeleteSpawnedObj() {
        Destroy(deleteObj);
    }

    public bool ValidateIPAddress(string ipAddress) {
        // Regular expression pattern for IPv4 address
        string pattern = @"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";

        // Regular expression options for case insensitive matching
        RegexOptions options = RegexOptions.IgnoreCase;

        // Check if the IP address matches the pattern
        bool isValidIP = Regex.IsMatch(ipAddress, pattern, options);

        return isValidIP;
    }
}
