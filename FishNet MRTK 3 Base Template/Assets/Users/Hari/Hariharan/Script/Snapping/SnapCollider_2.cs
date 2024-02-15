using FishNet.Object;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class SnapCollider_2 : NetworkBehaviour
{
    private NetworkObject networkObject;
    [SerializeField]
    private Rigidbody rb;//to freeze the rotations
    public ObjectType obj;//which of the 3 type
    [SerializeField]
    private Material outline;
    public AllRenderers allRenderers;

    public GameObject UnpinBtn;
    public GameObject ColorPanel;

    public string currentColor;
    bool isCan = true;



    private void Start() // Get NTObject & Outline to change red to green and vice versa
    {
      //  networkObject = GetComponent<NetworkObject>();
        networkObject =  GetComponentInParent<NetworkObject>();

        //allRenderers = GetComponent<AllRenderers>(); 
        outline = allRenderers.newOutline;

        SetRed(networkObject.ObjectId);
    }



    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {
                    //if (currentColor == "red")
                        SetGreen(networkObject.ObjectId);
                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    SetGreen(networkObject.ObjectId);
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    SetGreen(networkObject.ObjectId);
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    SetGreen(networkObject.ObjectId);
                }

                break;
            default:
                break;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        switch (other.tag)
        {
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {
                    
                    SetRed(networkObject.ObjectId);
                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    SetRed(networkObject.ObjectId);
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    SetRed(networkObject.ObjectId);
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    SetRed(networkObject.ObjectId);
                }

                break;
            default:
                break;
        }
    }



    [ServerRpc(RequireOwnership = false)]
    private void SetRed(int objID)
    {
        SetRedObserverRPC(objID);
    }

    [ObserversRpc(BufferLast = true)]
    private void SetRedObserverRPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor = Color.red;
            outlineColor.a = 0.4f;
            outline.SetColor("_OutlineColor", outlineColor);

            currentColor = "red";

            ColorPanel.SetActive(false); // set the all panel active when touch green
            UnpinBtn.SetActive(false);
        }
        
    }


    [ServerRpc(RequireOwnership = false)]
    private void SetGreen(int objID)
    {
        SetGreenObserverRPC( objID);
    }

    [ObserversRpc(BufferLast = true)]
    private void SetGreenObserverRPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor = Color.green;
            outlineColor.a = 0.4f;
            outline.SetColor("_OutlineColor", outlineColor);

            currentColor = "green";

            ColorPanel.SetActive(true); // set the all panel active when touch green
            UnpinBtn.SetActive(true);
        }

            
    }


    [ServerRpc(RequireOwnership = false)]
    public void SetRemoveColor(int objID)
    {
        SetRemoveObserverRPC( objID);
    }

    [ObserversRpc(BufferLast = true)]
    private void SetRemoveObserverRPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor.a = 0.0f;
            outline.SetColor("_OutlineColor", outlineColor);

            currentColor = "noColor";
        }
           
    }


    public void OnManipulationEnded() //give to local click
    {
        OnManipulationEndedRPC(networkObject.ObjectId);
    }

    [ServerRpc(RequireOwnership = false)]
        public void OnManipulationEndedRPC(int objID)
    {
        freezeContraints(objID);
    }

    [ObserversRpc(BufferLast = true)]
    private void freezeContraints(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            if (currentColor == "green")
            {
                if (obj == ObjectType.Ceiling)
                {
                    rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;


                }
                else if (obj == ObjectType.Floor)
                {
                    rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

                }
                else if (obj == ObjectType.Wall)
                {
                    rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                }
                SetRemoveColor(networkObject.ObjectId);
            }
        }
    }



    
    public void OnClickedWhenGreen()
    {
        OnClickedWhenGreenRPC(networkObject.ObjectId);
    }

    [ServerRpc(RequireOwnership = false)]
    public void OnClickedWhenGreenRPC(int objID)
    {
        OnClickedWhenGreenOB_RPC(objID);
    }

    [ObserversRpc(BufferLast = true)]
    private void OnClickedWhenGreenOB_RPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            if ((currentColor == "green") || (currentColor == "noColor"))
            {
                ColorPanel.SetActive(true);
                UnpinBtn.SetActive(true);
            }
        }
    }

    public void Unpin()
    {
        UnPinRPC(networkObject.ObjectId);
    }
    [ServerRpc(RequireOwnership = false)]
    private void UnPinRPC(int objID)
    {
        UnpinOb_RPC(objID);
    }
    [ObserversRpc(BufferLast = true)]
    private void UnpinOb_RPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            rb.constraints = RigidbodyConstraints.None;
            ColorPanel.SetActive(false);
            UnpinBtn.SetActive(false);
        }
    }
}
