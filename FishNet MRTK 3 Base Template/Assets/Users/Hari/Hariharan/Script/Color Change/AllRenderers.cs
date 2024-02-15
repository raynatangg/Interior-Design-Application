using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AllRenderers : MonoBehaviour//giving materials to objects
{
    //To assign meshes with materials
    public List<MeshRenderer> meshRenderers = new List<MeshRenderer>();
    //old material to make a copy
    public Material oldMaterial;
    public Material oldOutline;
    //new materials
    public Material newMaterial;//send this 2 when needed
    public Material newOutline;
    //list for new materials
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
