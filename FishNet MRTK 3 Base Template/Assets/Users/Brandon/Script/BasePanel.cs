using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePanel : NetworkBehaviour
{
    [SerializeField] GameObject panel;

    public void OnOffPanel() {
        if(base.IsOwner) panel.SetActive(!panel.activeSelf);
    }
}
