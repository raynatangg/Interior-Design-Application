using System;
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

        ServerBroadCasting.Instance.onClientReceiveSpawnObjApproval += SpawnObj;
        ServerBroadCasting.Instance.onClientReceiveDeletedSpawnObjApproval += DeleteSpawnedObj;
    }

    // Will Need to Combine With Hari's Spawnning Function
    public void SpawnObj(SpawnData_BC spawnData_BC) {
        Inventory.instance.loadingPanel.SetActive(false);
        if (spawnData_BC.isSpawnable) {
            GameObject obj = Instantiate(Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == spawnData_BC.objName).itemPrefab, Camera.main.transform.position + new Vector3(0, 0, 5), Quaternion.identity);
            SpawnedObjectScript objScript = obj.GetComponent<SpawnedObjectScript>();
            objScript.objData = Inventory.instance.spawnableItemList.FirstOrDefault(item => item.itemName == spawnData_BC.objName);
            obj.name = spawnData_BC.objName;
        } else {
            Inventory.instance.errorPanel.SetActive(true);
        }
    }

    public void DeleteSpawnedObj(SpawnDeleteData_BC spawnData_BC) {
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
