using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class snapCollider : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;//to freeze the rotations
    public ObjectType obj;//which of the 3 type
    [SerializeField]
    private Material outline;
    public AllRenderers allRenderers;


    public bool offCol = false;
    public bool notTouched = true;

    bool isCollided = false;

    bool isPinned = true;

    public GameObject UnpinBtn;
    public GameObject ColorPanel;


    private void Awake()
    {
        allRenderers = GetComponent<AllRenderers>();
        outline = allRenderers.newOutline;
        
    }
    private void Start()
    {
        Color outlineColor = outline.GetColor("_OutlineColor");
        outlineColor = Color.red;
        outlineColor.a = 0.4f;
        outline.SetColor("_OutlineColor", outlineColor);
       // outline.SetColor("_OutlineColor", Color.red);
        //outline.SetFloat("_Scale", 0.0f);
        //Color tempColor =
        //  outline.SetFloat("_Alpha", 0.0f);
        //  outline.SetFloat("_OutlineColor", );

        //tempColor.a = .4f;
        //outline.color = tempColor;
    }

    void OnTriggerEnter(Collider other)
    {

        switch (other.tag)
        {
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {
                    
                   if(!isCollided)
                    {
                        if(isPinned)
                        {
                            Color outlineColor = outline.GetColor("_OutlineColor");
                            outlineColor = Color.green;
                            outlineColor.a = 0.4f;
                            outline.SetColor("_OutlineColor", outlineColor);
                            isCollided = true;

                            
                        }
                        
                    }
                        

                    //Color outlineColor = outline.GetColor("_OutlineColor");
                    //outlineColor.a = 0.4f;
                    //outline.SetColor("_OutlineColor", outlineColor);
                    //outline.SetColor("_OutlineColor", Color.green);



                    

                   if(isPinned)
                    rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;


                    UnpinBtn.SetActive(true);

                    //change text to pinned



                    //when unpin - unfreeze them back + isCollided = true


                    //outline.SetColor("_OutlineColor", Color.green);
                    //outline.color = Color.green;
                    //              offCol = true;
                    //             notTouched = false;

                    //Color outlineColor = outline.GetColor("_OutlineColor");
                    //outlineColor.a = 0.4f;
                    //outline.SetColor("_OutlineColor", outlineColor);

                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    
                    rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                    //outline.color = Color.green;
                    outline.SetColor("_OutlineColor", Color.green);
                    offCol = true;
                    notTouched = false;

                    Color outlineColor = outline.GetColor("_OutlineColor");
                    outlineColor.a = 0.4f;
                    outline.SetColor("_OutlineColor", outlineColor);
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    
                    rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                    outline.SetColor("_OutlineColor", Color.green);
                    //outline.color = Color.green;
                    offCol = true;
                    notTouched = false;

                    Color outlineColor = outline.GetColor("_OutlineColor");
                    outlineColor.a = 0.4f;
                    outline.SetColor("_OutlineColor", outlineColor);
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    
                    rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                    outline.SetColor("_OutlineColor", Color.green);
                //    outline.color = Color.green;
                    offCol = true;
                    notTouched = false;

                    Color outlineColor = outline.GetColor("_OutlineColor");
                    outlineColor.a = 0.4f;
                    outline.SetColor("_OutlineColor", outlineColor);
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
        {//unpin

        //////    //check need condition checking
        //////    Color outlineColor = outline.GetColor("_OutlineColor");
        //////    outlineColor.a = 0.4f;
        //////    outline.SetColor("_OutlineColor", outlineColor);
        //////    outline.SetColor("_OutlineColor", Color.red);

        //////    offCol = false;

        //////notTouched = true;

        ////outline.color = Color.red;
        //outline.SetColor("_OutlineColor", Color.red);
        //    //outline.SetFloat("_Scale", 1.01f);
        //    offCol = false;


        UnpinBtn.SetActive(false);

    }

    public void ManipulationEnded()
    {
        ////////if(offCol)
        ////////{
        ////////    Debug.Log("worked");
        ////////     Color outlineColor = outline.GetColor("_OutlineColor");
        ////////    outlineColor.a = 0f;
        ////////    outline.SetColor("_OutlineColor", outlineColor);
        ////////    //Color currentColor = outline.color; 
        ////////    //currentColor.a = 0;
        ////////    //outline.color = currentColor;
        ////////    ////outline.color.a = 0f;
        ////////    //outline.SetFloat("_Scale", 0.0f);

        ////////              offCol=false;
        ////////}
        ////////if (notTouched)
        ////////{
        ////////    Color outlineColor = outline.GetColor("_OutlineColor");
        ////////    outlineColor.a = 0.4f;
        ////////    outline.SetColor("_OutlineColor", outlineColor);
        ////////    outline.SetColor("_OutlineColor", Color.red);
        ////////}

        //Color outlineColor = outline.GetColor("_OutlineColor");
        //outlineColor.a = 0.4f;
        //outline.SetColor("_OutlineColor", outlineColor);

        //outline.SetFloat("_Scale", 0f);
        if (isCollided)
        {
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor.a = 0.0f;
            outline.SetColor("_OutlineColor", outlineColor);
        }
        else
        {
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor = Color.red;
            outlineColor.a = 0.4f;
            outline.SetColor("_OutlineColor", outlineColor);
        }

        //outline.SetColor("_OutlineColor", Color.red);

        if(!isPinned)
        isPinned = true;
    }

    public void OnManipulationStarted()
    {
        bool clicked = false;
        if (isCollided)
        {
            if (isPinned)
            {
                //clicked = true;
                if (!clicked)
                {
                    ColorPanel.SetActive(true);
                    clicked = true;
                }
                else
                {
                    ColorPanel.SetActive(false);
                    clicked = false;
                }
            }
        }
        

        //if (isPinned)
        //{
        //    ColorPanel.SetActive(false);
        //}
            
        //////if(notTouched)
        //////{
        //////    Color outlineColor = outline.GetColor("_OutlineColor");
        //////    outlineColor.a = 0.4f;
        //////    outline.SetColor("_OutlineColor", outlineColor);
        //////    outline.SetColor("_OutlineColor", Color.red);
        //////}
        //////if (offCol)
        //////{
        //////    outline.SetColor("_OutlineColor", Color.green);
        //////    Color outlineColor = outline.GetColor("_OutlineColor");
        //////    outlineColor.a = 0.4f;
        //////    outline.SetColor("_OutlineColor", outlineColor);
        //////}
        //    Color outlineColor = outline.GetColor("_OutlineColor");
        //    outlineColor.a = 1f;
        //    outline.SetColor("_OutlineColor", outlineColor);

        //Color outlineColor = outline.GetColor("_OutlineColor");
        //outlineColor.a = 0.4f;
        //outline.SetColor("_OutlineColor", outlineColor);
        //outline.SetColor("_OutlineColor", Color.red);
        Color outlineColor = outline.GetColor("_OutlineColor");
        if (isCollided)
        {
           // Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor = Color.green;
            outlineColor.a = 0.4f;
            outline.SetColor("_OutlineColor", outlineColor);
            return;
        }

       // Color outlineColor = outline.GetColor("_OutlineColor");
        outlineColor = Color.red;
        outlineColor.a = 0.4f;
        outline.SetColor("_OutlineColor", outlineColor);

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


    public void UnPin()
    {
        isCollided = false;
        isPinned = false;
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        //rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        ColorPanel.SetActive(false);


        //when unpin - unfreeze them back + isCollided = true
    }
}
