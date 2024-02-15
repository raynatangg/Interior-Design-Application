using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceUpOnCollision : MonoBehaviour
{
    [SerializeField]
    private string tagName;

    private Quaternion initialRotation;

    void Start()
    {
        // Record the initial rotation when the object is spawned
        initialRotation = transform.rotation;
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the other is with the specific collider you want
        if (other.gameObject.CompareTag(tagName))
        {
            if((tagName == "Ceiling") || (tagName == "Floor")) 
             {
                Quaternion newRotation = Quaternion.Euler(initialRotation.x, transform.eulerAngles.y, initialRotation.z);
                // Reset the object's rotation to its initial rotation
                transform.rotation = newRotation;//initialRotation; use this if not working
            }
            else {
                transform.rotation = initialRotation;
            }
            
        }
    }
    
}
