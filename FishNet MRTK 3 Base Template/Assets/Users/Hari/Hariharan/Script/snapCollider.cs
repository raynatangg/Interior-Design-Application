using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class snapCollider : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;

    public ObjectType obj;

    [SerializeField]
    //private Outline outline;
    private Material outline;




    private bool offCol = false;


    public AllRenderers allRenderers;


    //[SerializeField]
    //private Object obj;

    private void Awake()
    {
        allRenderers = GetComponent<AllRenderers>();
        outline = allRenderers.newOutline;
        
    }
    private void Start()
    {
        outline.SetFloat("_Scale", 0.0f);
    }

    void OnTriggerEnter(Collider other)
    {

        switch (other.tag)
        {
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {
                    
                    rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                   outline.color = Color.green;
                    offCol = true;
                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    
                    rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                    outline.color = Color.green;
                    offCol = true;
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    
                    rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                    outline.color = Color.green;
                    offCol = true;
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    
                    rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                    outline.color = Color.green;
                    offCol = true;
                }

                break;
            default:
                break;
        }




        //        if (other.CompareTag("Ceiling"))
        //{

        //    //Debug.Log("hit");
        //    rb.constraints = RigidbodyConstraints.FreezePositionY;
        //    //SnapObjectToWall(other);
        //}
    }


    void OnTriggerExit(Collider other)
        {
        
        outline.color = Color.red;
        //outline.SetFloat("_Scale", 1.01f);
        offCol = false;
    }

    public void ManipulationEnded()
    {
        if(offCol)
        {
            //Color currentColor = outline.color; 
            //currentColor.a = 0;
            //outline.color = currentColor;
            ////outline.color.a = 0f;
            //outline.SetFloat("_Scale", 0.0f);
        }
        outline.SetFloat("_Scale", 0f);


    }

    public void OnManipulationStarted()
    {
        outline.SetFloat("_Scale", 1.005f);
    }



    void SnapObjectToWall(Collider other)
    {
        // Get the normal vector of the ceiling (assuming the ceiling is aligned with one of the axes)
        Vector3 ceilingNormal = -transform.up; // Assuming up is the direction opposite to the ceiling

        // Calculate the new position based on the ceiling normal
        Vector3 newPosition = other.ClosestPoint(transform.position);

        // Optionally, adjust the position to align with the ceiling as needed
        // For example, if you want the object to be flush against the ceiling, you might add the ceiling normal multiplied by half of the object's height

        // Apply the new position
        transform.position = newPosition;

        // Optionally, adjust the rotation as needed
        // For example, you might want to align the object's forward vector with the ceiling normal
        transform.forward = ceilingNormal;
    }
}
