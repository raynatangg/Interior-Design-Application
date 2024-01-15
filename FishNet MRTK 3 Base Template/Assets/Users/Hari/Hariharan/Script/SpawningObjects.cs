using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;
using System.Linq;

public class SpawningObjects : Singleton<SpawningObjects>
{

   // SpawningObjects spawningObjects;
    [SerializeField]
    List<Model_SO> models_SO = new List<Model_SO>();

    [SerializeField]
    float spawnDistance = 2.0f;

    //call this for spawning when clicked

    //public void Spawn(Object obj, Color color, string tag) {
    //    Model_SO SO = null;
    //    // Perform actions based on the received enum
    //    switch (obj) {
    //        case Object.Chair:
    //        SO = (models_SO.FirstOrDefault(obj => obj.name == "Chair"));
    //        break;
    //        case Object.Sofa:
    //        SO = (models_SO.FirstOrDefault(obj => obj.name == "Sofa"));
    //        break;
    //        case Object.Table:
    //        SO = (models_SO.FirstOrDefault(obj => obj.name == "Table"));
    //        break;
    //        case Object.Photo:
    //        SO = (models_SO.FirstOrDefault(obj => obj.name == "Photo"));
    //        break;
    //        case Object.C_Fan:
    //        SO = (models_SO.FirstOrDefault(obj => obj.name == "C_Fan"));
    //        break;
    //        case Object.Window:
    //        SO = (models_SO.FirstOrDefault(obj => obj.name == "Window"));
    //        break;


    //        default:
    //        Debug.LogError("Unknown object");
    //        break;
    //    }

    //    SpawningObj(SO, color, tag);
    //}

    public GameObject SpawningObj(Model_SO SO, Color color, string tag)
    {
        // Get the player's position and forward direction
        Vector3 playerPosition = transform.position;
        Vector3 playerForward = transform.forward;

        // Calculate the spawn position in front of the player
        Vector3 spawnPosition = playerPosition + playerForward * spawnDistance;

        // Instantiate the object at the calculated position
        GameObject ObjInstantiated = Instantiate(SO.prefabModel, spawnPosition, Quaternion.identity);
        ObjInstantiated.GetComponent<ColorAssigning>().newColor = color;
        ObjInstantiated.GetComponent<TagAssigning>().newtext = tag;
        return ObjInstantiated;
    }


}
