using FishNet.Broadcast;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using FishNet;
using FishNet.Broadcast;
using FishNet.Connection;
using FishNet.Object;

public class ColorChanging : NetworkBehaviour
{

    public NetworkObject ntObj;

    [SerializeField]
    //private Renderer[] objectRenderer;
    List<MeshRenderer> meshRenderers = new List<MeshRenderer>();
    public Color newColor;

    


    public struct WhatColor : IBroadcast
    {
        public Color colorI;
        public string gameObjName;
        //public ObjectId netObj;
        //public NetworkObject netObj;
        public int objID;
    }


    private void Awake()
    {
        ntObj = GetComponent<NetworkObject>();
    }

    private void Start()
    {
        meshRenderers = GetComponent<AllRenderers>().meshRenderers;
    }
    //public override void OnStartClient()
    //{
    //    base.OnStartClient();
    //    Debug.LogError(ntObj.ObjectId + "Is my ID");
    //}


    private void OnEnable()
    {
        InstanceFinder.ClientManager.RegisterBroadcast<WhatColor>(OnColorReceived);
        InstanceFinder.ServerManager.RegisterBroadcast<WhatColor>(OnClientColorReceived);
    }
    private void OnDisable()
    {
        InstanceFinder.ClientManager.UnregisterBroadcast<WhatColor>(OnColorReceived);
        InstanceFinder.ServerManager.UnregisterBroadcast<WhatColor>(OnClientColorReceived);
    }

    public void SendColor()//for button
    {
        WhatColor clr = new WhatColor()
        {
            colorI = newColor,//get which color //this is update to set later
            gameObjName = this.gameObject.name,
            objID = ntObj.ObjectId
            //netObj.ObjectId = this.gameObject.GetComponent<NetworkObject>().ObjectId
            //this.gameObject.GetComponent<NetworkConnection>().ClientId
            //netObj = this.gameObject.GetComponent<NetworkObject>()

            //matI = objectRenderer[0].material
        };

        if (InstanceFinder.IsServer)
            InstanceFinder.ServerManager.Broadcast(clr);
        else if (InstanceFinder.IsClient)
            InstanceFinder.ClientManager.Broadcast(clr);
    }

    private void OnColorReceived(WhatColor clr)
    {

        //if(this.gameObject.name == clr.gameObjName)
        //if (gameObject.GetComponent<NetworkObject>() == clr.netObj)
        if(gameObject.GetComponent<NetworkObject>().ObjectId == clr.objID)
        {
            // Renderer[] objectRendererI = this.objectRenderer;

            foreach (Renderer renderer in meshRenderers)
            {
               // Debug.Log(renderer.name);
                renderer.sharedMaterial.color = clr.colorI; //changed here
            }
        }
       

        //foreach (Renderer renderer in clr.objectRendererI)
        //{
        //    Debug.Log(renderer.name);
        //    renderer.sharedMaterial.color = clr.colorI; //changed here
        //}

        //clr.matI.color = clr.colorI;

        //Color of the object = clr.colorX;
        //foreach (Renderer renderer in objectRenderer)
        //{
        //    Debug.Log(renderer.name);
        //    renderer.sharedMaterial.color = clr.colorI; //changed here
        //}
    }
    private void OnClientColorReceived(NetworkConnection networkConnection, WhatColor clr)
    {
        InstanceFinder.ServerManager.Broadcast(clr);
    }




    

   
    public void ChangeColor(string colorName)
    {
        newColor = GetColorFromString(colorName);
        //objectRenderer = 
        foreach (MeshRenderer renderer in meshRenderers)
        {
            
            renderer.sharedMaterial.color = newColor; //changed here
        }
    }



    public Color GetColorFromString(string colorName)
    {
       // Convert the color name to lowercase for case-insensitive comparison
        colorName = colorName.ToLower();

        // Default color in case the provided color name is not recognized
        Color defaultColor = Color.white;


        switch (colorName)
        {
            case "red":
                return Color.red;

            case "blue":
                return Color.blue;

            case "green":
                return Color.green;
            case "black":
                return Color.black;

            case "yellow":
                return Color.yellow;

            case "cyan":
                return Color.cyan;

            // Add more color cases as needed

            default:
                Debug.LogWarning("Unrecognized color name: " + colorName);
                return defaultColor;
        }
    }

    public void ChangeRandomColor()
    {
        // Generate a random color
        Color newColor = new Color(Random.value, Random.value, Random.value);

        // Assign the new color to the object's material
        //objectRenderer.material.color = newColor;

        foreach (Renderer renderer in meshRenderers)
        {
            renderer.material.color = newColor;
        }
    }

    
}
