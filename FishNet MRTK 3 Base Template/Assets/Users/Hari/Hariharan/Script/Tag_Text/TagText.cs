using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet;
using static ColorChanging;
using FishNet.Broadcast;
using FishNet.Connection;

public class TagText : NetworkBehaviour //changing & syncing the text whenever changed (on btn click "Confirm")
{
    private NetworkObject networkObject;
    public TMP_InputField tagText;

    private void Start()
    {
        networkObject = GetComponent<NetworkObject>();
    }

    public void OnBtn()
    {
        //if(base.IsOwner)
        SetupTagOnServer(networkObject.ObjectId, tagText.text);
    }

    [ServerRpc(RequireOwnership = false)]//Req
    void SetupTagOnServer(int objID, string tgText)
    {
        
            if (networkObject.ObjectId == objID)
                ToAllRPC(objID, tgText);
    }

    [ObserversRpc(BufferLast = true)]
    private void ToAllRPC(int objID, string tgText)
    {
        if (networkObject.ObjectId == objID)
            tagText.text = tgText;
    }

}
