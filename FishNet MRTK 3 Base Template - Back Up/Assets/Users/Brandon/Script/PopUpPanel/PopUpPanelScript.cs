using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PopUpPanelScript : MonoBehaviour
{
    [SerializeField] TMP_Text messageText;
    [SerializeField] string[] messages;

    void OnEnable() {
        int i = Random.Range(0, messages.Length);
        messageText.text = messages[i];
    }
}
