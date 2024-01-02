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

    private void Update() {
        //if (changed) {
        //    tagText.text = TagName;
        //    changed = false;
        //}
    }

    void SetupTagOnClient(string oldTag, string newTag, bool asServer)
    {
        tagText.text = newTag;
        Debug.LogError(newTag);
        Debug.LogError(oldTag);
        //TagName = newTag;
        Debug.LogError("TELL ME WHY");
    }
    [ServerRpc(RequireOwnership = false)]
    void SetupTagOnServer(string tag) {
        Debug.LogError("I WANT IT THAT WAY");
        TagName = tag;
       // tagText.text = TagName;
        //testF();
    }
    private void OnDisable() {
        TagUpdate.tagUpdate -= SetupTagOnServer;
    }

    public void testF() {
        TagName = tagText.text;
        changed = true;
    }
    
}
