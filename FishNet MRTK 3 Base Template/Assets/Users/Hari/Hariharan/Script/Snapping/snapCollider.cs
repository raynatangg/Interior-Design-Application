using FishNet.Object;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;

public class snapCollider : NetworkBehaviour
{
    //private NetworkObject networkObject;

    //[SerializeField]
    //private Rigidbody rb;//to freeze the rotations
    //public ObjectType obj;//which of the 3 type
    //[SerializeField]
    //private Material outline;
    //public AllRenderers allRenderers;


    //public bool offCol = false;
    //public bool notTouched = true;

    //bool isCollided = false;

    //bool isPinned = true;

    //public GameObject UnpinBtn;
    //public GameObject ColorPanel;


    //private void Awake()
    //{
    //    allRenderers = GetComponent<AllRenderers>();
    //    outline = allRenderers.newOutline;

    //    networkObject = GetComponent<NetworkObject>();

    //}
    //private void Start()
    //{
    //    Color outlineColor = outline.GetColor("_OutlineColor");
    //    outlineColor = Color.red;
    //    outlineColor.a = 0.4f;
    //    outline.SetColor("_OutlineColor", outlineColor);
    //}

    //void OnTriggerEnter(Collider other)
    //{

    //    switch (other.tag)
    //    {
    //        case "Ceiling":
    //            //must check thisif(obj.Ceiling)
    //            if (obj == ObjectType.Ceiling)
    //            {

    //               if(!isCollided)
    //                {
    //                    if(isPinned)
    //                    {
    //                        Color outlineColor = outline.GetColor("_OutlineColor");
    //                        outlineColor = Color.green;
    //                        outlineColor.a = 0.4f;
    //                        outline.SetColor("_OutlineColor", outlineColor);
    //                        isCollided = true;

    //                    }

    //                }

    //               if(isPinned)
    //                rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;


    //                UnpinBtn.SetActive(true);

    //            }
    //            break;
    //        case "Floor":
    //            //
    //            if (obj == ObjectType.Floor)
    //            {
    //                if (!isCollided)
    //                {
    //                    if (isPinned)
    //                    {
    //                        Color outlineColor = outline.GetColor("_OutlineColor");
    //                        outlineColor = Color.green;
    //                        outlineColor.a = 0.4f;
    //                        outline.SetColor("_OutlineColor", outlineColor);
    //                        isCollided = true;

    //                    }

    //                }


    //                if (isPinned)
    //                    rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;


    //                UnpinBtn.SetActive(true);
    //            }

    //            break;
    //        case "Wall_Left_Right":
    //            //
    //            if (obj == ObjectType.Wall)
    //            {

    //                if (!isCollided)
    //                {
    //                    if (isPinned)
    //                    {
    //                        Color outlineColor = outline.GetColor("_OutlineColor");
    //                        outlineColor = Color.green;
    //                        outlineColor.a = 0.4f;
    //                        outline.SetColor("_OutlineColor", outlineColor);
    //                        isCollided = true;

    //                    }

    //                }

    //                if (isPinned)
    //                    rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;


    //                UnpinBtn.SetActive(true);


    //                //rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    //                //outline.SetColor("_OutlineColor", Color.green);
    //                //offCol = true;
    //                //notTouched = false;

    //                //Color outlineColor = outline.GetColor("_OutlineColor");
    //                //outlineColor.a = 0.4f;
    //                //outline.SetColor("_OutlineColor", outlineColor);
    //            }

    //            break;
    //        case "Wall_Front_Back":
    //            //
    //            if (obj == ObjectType.Wall)
    //            {

    //                if (!isCollided)
    //                {
    //                    if (isPinned)
    //                    {
    //                        Color outlineColor = outline.GetColor("_OutlineColor");
    //                        outlineColor = Color.green;
    //                        outlineColor.a = 0.4f;
    //                        outline.SetColor("_OutlineColor", outlineColor);
    //                        isCollided = true;

    //                    }

    //                }

    //                if (isPinned)
    //                    rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;


    //                UnpinBtn.SetActive(true);

    //                //rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    //                //outline.SetColor("_OutlineColor", Color.green);
    //                //offCol = true;
    //                //notTouched = false;

    //                //Color outlineColor = outline.GetColor("_OutlineColor");
    //                //outlineColor.a = 0.4f;
    //                //outline.SetColor("_OutlineColor", outlineColor);
    //            }

    //            break;
    //        default:
    //            break;
    //    }
    //}


    //void OnTriggerExit(Collider other)
    //    {//unpin

    //    UnpinBtn.SetActive(false);

    //}

    //public void ManipulationEnded()
    //{
    //    if (isCollided)
    //    {

    //        //send rpc here of that specific object to hide color
    //        Color outlineColor = outline.GetColor("_OutlineColor");
    //        outlineColor.a = 0.0f;
    //        outline.SetColor("_OutlineColor", outlineColor);

    //        SetOnServer(networkObject.ObjectId);
    //    }
    //    else
    //    {
    //        Color outlineColor = outline.GetColor("_OutlineColor");
    //        outlineColor = Color.red;
    //        outlineColor.a = 0.4f;
    //        outline.SetColor("_OutlineColor", outlineColor);
    //    }

    //    if(!isPinned)
    //    isPinned = true;
    //}
    //[ServerRpc(RequireOwnership = false)]
    //void SetOnServer(int objID)
    //{
    //    if (networkObject.ObjectId == objID)
    //        ToAllRPC(objID);
    //}

    //[ObserversRpc]
    //private void ToAllRPC(int objID)
    //{
    //    if (networkObject.ObjectId == objID)
    //    {
    //        Color outlineColor = outline.GetColor("_OutlineColor");
    //        outlineColor.a = 0.0f;
    //        outline.SetColor("_OutlineColor", outlineColor);
    //    }
    //}




    //public void OnManipulationStarted()
    //{
    //    bool clicked = false;
    //    if (isCollided)
    //    {
    //        if (isPinned)
    //        {
    //            //clicked = true;
    //            if (!clicked)
    //            {
    //                ColorPanel.SetActive(true);
    //                clicked = true;
    //            }
    //            else
    //            {
    //                ColorPanel.SetActive(false);
    //                clicked = false;
    //            }
    //        }
    //    }

    //    Color outlineColor = outline.GetColor("_OutlineColor");
    //    if (isCollided)
    //    {
    //       // Color outlineColor = outline.GetColor("_OutlineColor");
    //        outlineColor = Color.green;
    //        outlineColor.a = 0.4f;
    //        outline.SetColor("_OutlineColor", outlineColor);
    //        return;
    //    }

    //   // Color outlineColor = outline.GetColor("_OutlineColor");
    //    outlineColor = Color.red;
    //    outlineColor.a = 0.4f;
    //    outline.SetColor("_OutlineColor", outlineColor);
    //}


    //public void UnPin()
    //{
    //    isCollided = false;
    //    isPinned = false;
    //    rb.constraints = RigidbodyConstraints.None;
    //    rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    //    //rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

    //    ColorPanel.SetActive(false);
    //}

    private NetworkObject networkObject;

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
        networkObject = GetComponent<NetworkObject>();

    }
    private void Start()
    {
        Color outlineColor = outline.GetColor("_OutlineColor");
        outlineColor = Color.red;
        outlineColor.a = 0.4f;
        outline.SetColor("_OutlineColor", outlineColor);
    }

    void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {
                    if (isPinned)
                    {
                        if (!isCollided) // havent collide first time
                        {
                            SetGreen();
                        }
                        else
                        {
                            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
                        }
                    }
                    UnpinBtn.SetActive(true);
                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    if (isPinned)
                    {
                        if (!isCollided)
                        {
                            SetGreen();
                        }
                        else
                        {
                            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
                        }
                    }
                    UnpinBtn.SetActive(true);
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    if (isPinned)
                    {
                        if (!isCollided)
                        {
                            SetGreen();
                        }
                        else
                        {
                            rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
                        }
                    }
                    UnpinBtn.SetActive(true);
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    if (isPinned)
                    {
                        if (!isCollided)
                        {
                            SetGreen();
                        }
                        else
                        {
                            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

                        }
                    }
                    UnpinBtn.SetActive(true);
                }

                break;
            default:
                break;
        }
    }


    private void SetGreen()
    {

        Color outlineColor = outline.GetColor("_OutlineColor");
        outlineColor = Color.green;
        outlineColor.a = 0.4f;
        outline.SetColor("_OutlineColor", outlineColor);
        isCollided = true;
    }

    void OnTriggerExit(Collider other)
    {
        UnpinBtn.SetActive(false);
        TurnRedRPC(networkObject.ObjectId);
    }

    public void ManipulationEnded()
    {
        if (PlayerInstance.instance.playerScript.currentState == TypeOfState.Deleting) return;
        if (isCollided)
        {
            //send rpc here of that specific object to hide color
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor.a = 0.0f;
            outline.SetColor("_OutlineColor", outlineColor);

            SetOnServer(networkObject.ObjectId);
        }
        else
        {
            TurnRedRPC(networkObject.ObjectId);
        }

        if (!isPinned)
            isPinned = true;
    }

    [ObserversRpc]
    private void TurnRedRPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor = Color.red;
            outlineColor.a = 0.4f;
            outline.SetColor("_OutlineColor", outlineColor);
        }
            
    }

    [ServerRpc(RequireOwnership = false)]
    void SetOnServer(int objID)
    {
        if (networkObject.ObjectId == objID)
            ToAllRPC(objID);
    }

    [ObserversRpc]
    private void ToAllRPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor.a = 0.0f;
            outline.SetColor("_OutlineColor", outlineColor);
        }
    }




    public void OnManipulationStarted()
    {

        if (PlayerInstance.instance.playerScript.currentState == TypeOfState.Deleting) return;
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

        Color outlineColor = outline.GetColor("_OutlineColor");
        if (isCollided)
        {
            //// Color outlineColor = outline.GetColor("_OutlineColor");
            //outlineColor = Color.green;
            //outlineColor.a = 0.4f;
            //outline.SetColor("_OutlineColor", outlineColor);
            //return;
            SetGreen();
            return;
        }

        //// Color outlineColor = outline.GetColor("_OutlineColor");
        //outlineColor = Color.red;
        //outlineColor.a = 0.4f;
        //outline.SetColor("_OutlineColor", outlineColor);
        TurnRedRPC(networkObject.ObjectId);
    }


    public void UnPin()
    {
        isCollided = false;
        isPinned = false;
        rb.constraints = RigidbodyConstraints.None;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        //rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        ColorPanel.SetActive(false);
    }
}
