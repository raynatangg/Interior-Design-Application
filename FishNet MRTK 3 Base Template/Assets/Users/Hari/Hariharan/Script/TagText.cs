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

public class TagText : NetworkBehaviour
{
    //[SerializeField] TextMeshProUGUI tagText;

   // private int objID;

    private NetworkObject networkObject;


   
    private void Start()
    {
        networkObject = GetComponent<NetworkObject>();
    }

    //[SyncVar(OnChange = nameof(SetupTagOnClient))]
    //string TagName;
    //bool changed = false;


    public void OnBtn()
    {
        //if(base.IsOwner)
        SetupTagOnServer(networkObject.ObjectId, tagText.text);
    }
    

    //private void OnEnable()
    //{
    //    TagUpdate.tagUpdate += SetupTagOnServer;
    //}
    //void SetupTagOnClient(string oldTag, string newTag, bool asServer)
    //{
    //    if (networkObject.ObjectId == objID)
    //        tagText.text = newTag;
    //}

    [ServerRpc(RequireOwnership = false)]//Req
    void SetupTagOnServer(int objID, string tgText)
    {
        
            if (networkObject.ObjectId == objID)
                ToAllRPC(objID, tgText);

        //ToAllRPC(objID, tgText);

        //TagName = tagText.text;
        //objID = obj_ID;
    }

    [ObserversRpc]
    private void ToAllRPC(int objID, string tgText)
    {
        if (networkObject.ObjectId == objID)
            tagText.text = tgText;
    }
    //private void OnDisable()
    //{
    //    TagUpdate.tagUpdate -= SetupTagOnServer;
    //}



    public TMP_InputField tagText;
   // public NetworkObject ntObj;
    //public struct whatTag : IBroadcast
    //{
    //    public int objID;
    //    public string tagTxt;
    //}

    //private void Awake()
    //{
    //    ntObj = GetComponent<NetworkObject>();
    //}


    //private void OnEnable()
    //{
    //    InstanceFinder.ClientManager.RegisterBroadcast<whatTag>(OnTagReceived);
    //    InstanceFinder.ServerManager.RegisterBroadcast<whatTag>(OnClienTagReceived);
    //}
    //private void OnDisable()
    //{
    //    InstanceFinder.ClientManager.UnregisterBroadcast<whatTag>(OnTagReceived);
    //    InstanceFinder.ServerManager.UnregisterBroadcast<whatTag>(OnClienTagReceived);
    //}

    //public void SendColor()//for button
    //{
    //    whatTag tg = new whatTag()
    //    {

    //        tagTxt = tagText.text.ToString(),

    //    };

    //    if (InstanceFinder.IsServer)
    //        InstanceFinder.ServerManager.Broadcast(tg);
    //    else if (InstanceFinder.IsClient)
    //        InstanceFinder.ClientManager.Broadcast(tg);
    //}

    //private void OnTagReceived(whatTag tg)
    //{


    //    if (gameObject.GetComponent<NetworkObject>().ObjectId == tg.objID)
    //    {
    //        tagText.text = tg.tagTxt;
    //    }

    //}

    //private void OnClienTagReceived(NetworkConnection networkConnection, whatTag tg)
    //{
    //    InstanceFinder.ServerManager.Broadcast(tg);
    //}
}
