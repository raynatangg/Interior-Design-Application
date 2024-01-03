using FishNet.Broadcast;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using FishNet;
using FishNet.Broadcast;
using FishNet.Connection;

public class ColorChanging : MonoBehaviour
{
    public struct WhatColor : IBroadcast
    {
        public Color colorX;
    }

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
            colorX = newColor//get which color //this is update to set later
        };

        if (InstanceFinder.IsServer)
            InstanceFinder.ServerManager.Broadcast(clr);
        else if (InstanceFinder.IsClient)
            InstanceFinder.ClientManager.Broadcast(clr);
    }

    private void OnColorReceived(WhatColor clr)
    {

        //Color of the object = clr.colorX;
        foreach (Renderer renderer in objectRenderer)
        {
            renderer.sharedMaterial.color = clr.colorX; //changed here
        }
    }
    private void OnClientColorReceived(NetworkConnection networkConnection, WhatColor clr)
    {
        InstanceFinder.ServerManager.Broadcast(clr);
    }




    [SerializeField]
    private Renderer[] objectRenderer;
    public Color newColor;
    public void ChangeColor(string colorName)
    {
        newColor = GetColorFromString(colorName);
        foreach (Renderer renderer in objectRenderer)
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

        foreach (Renderer renderer in objectRenderer)
        {
            renderer.material.color = newColor;
        }
    }

    
}
