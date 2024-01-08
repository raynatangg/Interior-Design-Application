using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AllRenderers : MonoBehaviour
{
    //[SerializeField]
    //private Renderer[] objectRenderer;
    
    //MeshRenderer[] meshRenderers;

    public List<MeshRenderer> meshRenderers = new List<MeshRenderer>();


    public Material oldMaterial;
    public Material oldOutline;

    public Material newMaterial;//send this 2 when needed
    public Material newOutline;

    //  public Material[] newMaterials;

    public List<Material> newMaterials = new List<Material>();


    private void Awake()
    {
        newMaterial = new Material(oldMaterial);
         newOutline = new Material(oldOutline);

        //test
        newMaterial.name = "newMaterial";
        newOutline.name = "newOutline";

        //newMaterial.Add
        //newMaterials[0] = newMaterial;
        //newMaterials[1] = newOutline;

        //myMaterialList.Add(newMaterial);

        newMaterials.Add(newMaterial);
        newMaterials.Add(newOutline);


        foreach (MeshRenderer renderer in meshRenderers)
        {
            //renderer.materials[0] = newMaterials[0];
            // renderer.materials[0] = new Material[1];
            renderer.materials = newMaterials.ToArray();
            //renderer.materials = newMaterial;
            //renderer.materials[1] = newOutline;

            ////Material[] newMaterials = new Material[meshRenderer.materials.Length + materialsToAdd.Length];

            //renderer.material = newMaterial;
            //// Change the material of each Renderer to the new shared material
            //renderer.material = newMaterial;
        }
    }
}
