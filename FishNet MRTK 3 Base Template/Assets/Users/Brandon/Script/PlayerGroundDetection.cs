using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundDetection : MonoBehaviour
{
    public GameObject popUpPanel;

    private void Start() {
        popUpPanel = GameObject.Find("Room Detection");
    }

    private void OnTriggerEnter(Collider other) {
        if (other.tag == "Floor") {
            if (popUpPanel) popUpPanel.SetActive(false);
            Debug.Log("Enter");
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.tag == "Floor") {
            if(popUpPanel) popUpPanel.SetActive(true);
            Debug.Log("Exit");
        }
    }
}
