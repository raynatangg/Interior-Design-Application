using FishNet.Object;
using System.Collections.Generic;
using UnityEngine;

public class ColorChanging : NetworkBehaviour
{

    
    public Color newColor;

    [SerializeField]
    List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

    private void Awake()
    {
        meshRenderers = GetComponent<AllRenderers>().meshRenderers;
    }


    private void Start()
    {
        
    }


    public void ChangeColor(string colorName) //first we can get the color here locally when click on red ball + changing locally
    {

        newColor = GetColorFromString(colorName);

        changeColor_Server_RPC( newColor);
        //objectRenderer = 
        
    }
    [ServerRpc(RequireOwnership = false)]
    private void changeColor_Server_RPC( Color newColor)
    {
        changeColor_Observer_RPC( newColor);



    }



    [ObserversRpc(BufferLast = true)]
    private void changeColor_Observer_RPC( Color newColor)
    {
        
            Debug.Log("work");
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
            case "random":
                Color newColor = new Color(Random.value, Random.value, Random.value);
                return newColor;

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


    ///////////////////////////////////////////////////////////////////////////


    //[SerializeField]
    //List<MeshRenderer> meshRenderers = new List<MeshRenderer>();
    //public Color newColor;

    //public struct WhatColor : IBroadcast
    //{
    //    public Color colorI;
    //    public string gameObjName;
    //    public int objID;
    //}


    //private void Awake()
    //{
    //    ntObj = GetComponent<NetworkObject>();
    //}

    //private void Start()
    //{
    //    meshRenderers = GetComponent<AllRenderers>().meshRenderers;
    //}


    //private void OnEnable()
    //{
    //    InstanceFinder.ClientManager.RegisterBroadcast<WhatColor>(OnColorReceived);
    //    InstanceFinder.ServerManager.RegisterBroadcast<WhatColor>(OnClientColorReceived);
    //}
    //private void OnDisable()
    //{
    //    InstanceFinder.ClientManager.UnregisterBroadcast<WhatColor>(OnColorReceived);
    //    InstanceFinder.ServerManager.UnregisterBroadcast<WhatColor>(OnClientColorReceived);
    //}

    //public void SendColor()//this btn click is after the local change color (same btn click also)
    //{
    //    WhatColor clr = new WhatColor()
    //    {
    //        colorI = newColor,//get which color //this is update to set later
    //        gameObjName = this.gameObject.name,
    //        objID = ntObj.ObjectId

    //    };

    //    if (InstanceFinder.IsServer)
    //        InstanceFinder.ServerManager.Broadcast(clr);
    //    else if (InstanceFinder.IsClient)
    //        InstanceFinder.ClientManager.Broadcast(clr);
    //}

    //private void OnColorReceived(WhatColor clr)
    //{



    //    OnColorReceived_Server_RPC(clr);

    //}
    //[ServerRpc(RequireOwnership = false)]
    //private void OnColorReceived_Server_RPC(WhatColor clr)
    //{
    //    OnColorReceived_OB_RPC(clr);
    //}

    //[ObserversRpc(BufferLast = true)]
    //private void OnColorReceived_OB_RPC(WhatColor clr)
    //{
    //    if (gameObject.GetComponent<NetworkObject>().ObjectId == clr.objID)
    //    {


    //        foreach (Renderer renderer in meshRenderers)
    //        {

    //            renderer.sharedMaterial.color = clr.colorI; //changed here
    //        }
    //    }
    //}
    //private void OnClientColorReceived(NetworkConnection networkConnection, WhatColor clr)
    //{
    //    InstanceFinder.ServerManager.Broadcast(clr);
    //}


    //public void ChangeColor(string colorName) //first we can get the color here locally when click on red ball + changing locally
    //{
    //    newColor = GetColorFromString(colorName);
    //    //objectRenderer = 
    //    foreach (MeshRenderer renderer in meshRenderers)
    //    {

    //        renderer.sharedMaterial.color = newColor; //changed here
    //    }
    //}

    //public Color GetColorFromString(string colorName)
    //{
    //    // Convert the color name to lowercase for case-insensitive comparison
    //    colorName = colorName.ToLower();

    //    // Default color in case the provided color name is not recognized
    //    Color defaultColor = Color.white;


    //    switch (colorName)
    //    {
    //        case "red":
    //            return Color.red;

    //        case "blue":
    //            return Color.blue;

    //        case "green":
    //            return Color.green;
    //        case "black":
    //            return Color.black;

    //        case "yellow":
    //            return Color.yellow;

    //        case "cyan":
    //            return Color.cyan;
    //        case "random":
    //            Color newColor = new Color(Random.value, Random.value, Random.value);
    //            return newColor;

    //        // Add more color cases as needed

    //        default:
    //            Debug.LogWarning("Unrecognized color name: " + colorName);
    //            return defaultColor;
    //    }
    //}

    //public void ChangeRandomColor()
    //{
    //    // Generate a random color
    //    Color newColor = new Color(Random.value, Random.value, Random.value);

    //    // Assign the new color to the object's material
    //    //objectRenderer.material.color = newColor;

    //    foreach (Renderer renderer in meshRenderers)
    //    {
    //        renderer.material.color = newColor;
    //    }
    //}


}
