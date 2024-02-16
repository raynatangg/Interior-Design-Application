using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorAssigning : Singleton<ColorAssigning> // change the color of this script to have a starting color only
{
    public Material targetMaterial;
    public Color newColor = Color.red;

    public AllRenderers allRenderers;

    private void Awake()
    {
        allRenderers = GetComponent<AllRenderers>();
    }

    void Start()
    {
        //targetMaterial = allRenderers.newMaterial;
        //// Check if the target material is assigned
        //if (targetMaterial != null)
        //{
        //    // Assign the new color to the material's color property
        //    targetMaterial.color = newColor;
        //}
        //else
        //{
        //    Debug.LogWarning("Target material is not assigned. Please assign a material.");
        //}
    }
}
