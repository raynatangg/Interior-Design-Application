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
    public  TMP_InputField tagText;
    public NetworkObject ntObj;
    private void Awake()
    {
        ntObj = GetComponent<NetworkObject>();
    }

    //private int objID;

    //private NetworkObject networkObject;
    //private void Start()
    //{
    //    networkObject = GetComponent<NetworkObject>();
    //}
    //[SyncVar(OnChange = nameof(SetupTagOnClient))]
    //string TagName;
    //bool changed = false;

    //private void OnEnable() {
    //    TagUpdate.tagUpdate += SetupTagOnServer;
    //}
    //void SetupTagOnClient(string oldTag, string newTag, bool asServer)
    //{
    //    if(networkObject.ObjectId == objID)
    //    tagText.text = newTag;
    //}

    //[ServerRpc(RequireOwnership = false)]
    //void SetupTagOnServer(string tag, int obj_ID) 
    //{

    //    TagName = tag;
    //    objID = obj_ID;
    //}
    //private void OnDisable() {
    //    TagUpdate.tagUpdate -= SetupTagOnServer;
    //}

    public struct whatTag : IBroadcast
    {
        public int objID;
        public string tagTxt;
    }

    private void OnEnable()
    {
        InstanceFinder.ClientManager.RegisterBroadcast<whatTag>(OnTagReceived);
        InstanceFinder.ServerManager.RegisterBroadcast<whatTag>(OnClienTagReceived);
    }
    private void OnDisable()
    {
        InstanceFinder.ClientManager.UnregisterBroadcast<whatTag>(OnTagReceived);
        InstanceFinder.ServerManager.UnregisterBroadcast<whatTag>(OnClienTagReceived);
    }

    public void SendColor()//for button
    {
        whatTag tg = new whatTag()
        {
            //colorI = newColor,//get which color //this is update to set later
            tagTxt = tagText.ToString(),
            objID = ntObj.ObjectId
            //netObj.ObjectId = this.gameObject.GetComponent<NetworkObject>().ObjectId
            //this.gameObject.GetComponent<NetworkConnection>().ClientId
            //netObj = this.gameObject.GetComponent<NetworkObject>()

            //matI = objectRenderer[0].material
        };

        if (InstanceFinder.IsServer)
            InstanceFinder.ServerManager.Broadcast(tg);
        else if (InstanceFinder.IsClient)
            InstanceFinder.ClientManager.Broadcast(tg);
    }

    private void OnTagReceived(whatTag tg)
    {

        //if(this.gameObject.name == clr.gameObjName)
        //if (gameObject.GetComponent<NetworkObject>() == clr.netObj)
        if (gameObject.GetComponent<NetworkObject>().ObjectId == tg.objID)
        {
            // Renderer[] objectRendererI = this.objectRenderer;

            //foreach (Renderer renderer in meshRenderers)
            //{
            //    // Debug.Log(renderer.name);
            //    renderer.sharedMaterial.color = tg.colorI; //changed here
            //}
            tagText.text = tg.tagTxt;
        }

    }

    private void OnClienTagReceived(NetworkConnection networkConnection, whatTag tg)
    {
        InstanceFinder.ServerManager.Broadcast(tg);
    }
}
