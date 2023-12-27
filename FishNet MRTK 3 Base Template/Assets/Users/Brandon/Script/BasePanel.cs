using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePanel : MonoBehaviour
{
    [SerializeField] GameObject panel;

    public void OnOffPanel() {
        panel.SetActive(!panel.activeSelf);
    }
}
