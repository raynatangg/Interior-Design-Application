using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundDetection : MonoBehaviour
{
    public GameObject popUpPanel;

    private void OnTriggerEnter(Collider other) {
        if (other.tag == "Floor") {
            popUpPanel.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.tag == "Floor") {
            popUpPanel.SetActive(true);
        }
    }
}
