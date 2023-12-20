using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class TemperoryScript : MonoBehaviour
{
    public static TemperoryScript instance;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }

    public void SpawnObj(GameObject obj) {
        Instantiate(obj, Camera.main.transform.position + new Vector3(0, 0, 5), Quaternion.identity);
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
