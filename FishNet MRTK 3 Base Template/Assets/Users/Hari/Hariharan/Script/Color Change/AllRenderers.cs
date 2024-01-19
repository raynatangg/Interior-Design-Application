using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AllRenderers : MonoBehaviour//giving materials to objects
{
    public List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

    public Material oldMaterial;
    public Material oldOutline;

    public Material newMaterial;//send this 2 when needed
    public Material newOutline;

    public List<Material> newMaterials = new List<Material>();


    private void Awake()
    {
        newMaterial = new Material(oldMaterial);
         newOutline = new Material(oldOutline);

        newMaterial.name = "newMaterial";
        newOutline.name = "newOutline";

        newMaterials.Add(newMaterial);
        newMaterials.Add(newOutline);


        foreach (MeshRenderer renderer in meshRenderers)
        {
            renderer.materials = newMaterials.ToArray();
        }
    }
}
