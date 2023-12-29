using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class TagText : NetworkBehaviour
{
    [SerializeField] TextMeshProUGUI tagText;

    [SyncVar(OnChange = nameof(SetupTagOnClient))]
    string TagName;

    private void OnEnable()
    {
        TagUpdate.tagUpdate += SetupTagOnServer;
    }

    void SetupTagOnClient(string oldTag, string newTag, bool asServer)
    {
        tagText.text = newTag;
    }
    [ServerRpc]
    void SetupTagOnServer(string tag)
    {
        TagName = tag;
    }
    private void OnDisable()
    {
        TagUpdate.tagUpdate -= SetupTagOnServer;
    }
}
