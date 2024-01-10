using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class TagText : NetworkBehaviour
{
    //[SerializeField] TextMeshProUGUI tagText;
    [SerializeField] TMP_InputField tagText;

    [SyncVar(OnChange = nameof(SetupTagOnClient))]
    string TagName;
    bool changed = false;

    private void OnEnable() {
        TagUpdate.tagUpdate += SetupTagOnServer;
    }
    void SetupTagOnClient(string oldTag, string newTag, bool asServer)
    {
        tagText.text = newTag;
    }

    [ServerRpc(RequireOwnership = false)]
    void SetupTagOnServer(string tag) 
    {
        
        TagName = tag;
    }
    private void OnDisable() {
        TagUpdate.tagUpdate -= SetupTagOnServer;
    }
    
}
