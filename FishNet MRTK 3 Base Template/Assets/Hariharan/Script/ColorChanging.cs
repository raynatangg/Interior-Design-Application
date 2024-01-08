using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ColorChanging : MonoBehaviour
{
    [SerializeField]
    private Renderer[] objectRenderer;
    public void ChangeColor(string colorName)
    {
        Color newColor = GetColorFromString(colorName);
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
