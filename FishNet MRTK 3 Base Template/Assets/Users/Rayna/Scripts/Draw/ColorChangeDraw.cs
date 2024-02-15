using FishNet.Broadcast;
using System.Collections.Generic;
using UnityEngine;
using FishNet;
using FishNet.Connection;
using FishNet.Object;

public class ColorChangeDraw : NetworkBehaviour
{
    List<LineRenderer> lineRenderers = new List<LineRenderer>();
    public Color newColor;

    //public struct WhatColor : IBroadcast
    //{
    //    public Color colorI;
    //    public string gameObjName;
    //    public int objID;
    //}

    public void ChangeColor(string colorName)
    {
        newColor = GetColorFromString(colorName);
        foreach (LineRenderer renderer in lineRenderers)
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

        foreach (LineRenderer renderer in lineRenderers)
        {
            renderer.material.color = newColor;
        }
    }


}