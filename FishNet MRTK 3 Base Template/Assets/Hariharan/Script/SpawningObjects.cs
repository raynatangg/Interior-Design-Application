using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.XR.Interaction.Toolkit;

public class SpawningObjects : Singleton<SpawningObjects>
{

   // SpawningObjects spawningObjects;
    [SerializeField]
    List<Model_SO> models_SO = new List<Model_SO>();

    [SerializeField]
    float spawnDistance = 2.0f;

    //call this for spawning when clicked
   
    public void Spawn(Object obj, Color color, string tag)
    {
        // Perform actions based on the received enum
        switch (obj)
        {
            case Object.Chair:
                SpawningObj(models_SO[0], color, tag);
                break;
            case Object.Sofa:          
                SpawningObj(models_SO[1], color, tag);
                break;

            case Object.Table:
                SpawningObj(models_SO[2], color, tag);
                break;

            
            default:
                Debug.LogError("Unknown object");
                break;
        }
    }

    void SpawningObj(Model_SO SO, Color color, string tag)
    {
        // Get the player's position and forward direction
        Vector3 playerPosition = transform.position;
        Vector3 playerForward = transform.forward;

        // Calculate the spawn position in front of the player
        Vector3 spawnPosition = playerPosition + playerForward * spawnDistance;

        // Instantiate the object at the calculated position
        GameObject ObjInstantiated = Instantiate(SO.objModel, spawnPosition, Quaternion.identity);
        ObjInstantiated.GetComponent<ColorAssigning>().newColor = color;
        ObjInstantiated.GetComponent<TagAssigning>().newtext = tag;

    }


}
