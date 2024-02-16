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

    //public bool isPinching = false;


    //public void TurnOnPinching()
    //{
    //    isPinching = !isPinching;
    //}

    // [SerializeField] SpawnedObjectScript spawnedObjectScript;

    private void Start() // Get NTObject & Outline to change red to green and vice versa
    {
        //  networkObject = GetComponent<NetworkObject>();
        networkObject = GetComponentInParent<NetworkObject>();

        //allRenderers = GetComponent<AllRenderers>(); 
        outline = allRenderers.newOutline;

        //SetRed(networkObject.ObjectId);

        Color outlineColor = outline.GetColor("_OutlineColor");
        outlineColor = Color.red;
        outlineColor.a = 0.4f;
        outline.SetColor("_OutlineColor", outlineColor);
        currentColor = "red";
        ColorPanel.SetActive(false); // set the all panel active when touch green
        UnpinBtn.SetActive(false);
    }


<<<<<<< Updated upstream
    private void OnTriggerEnter(Collider other) {
        switch (other.tag) {
=======

    private void OnTriggerEnter(Collider other)
    {
        //if (!isPinching)
        //    return;
        Debug.Log("Test_enter");
        //if (spawnedObjectScript.isSnap) return;
        switch (other.tag)
        {
>>>>>>> Stashed changes
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {
                    //if (currentColor == "red")
                    SetGreen();
                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    SetGreen();
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    SetGreen();
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    SetGreen();
                }

                break;
            default:
                break;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        //if (!isPinching)
        //    return;
        Debug.Log("Test_enter");
        //if (spawnedObjectScript.isSnap) return;
        switch (other.tag)
        {
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {
                    //if (currentColor == "red")
                    OnManipulationEndedRPC();
                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    OnManipulationEndedRPC();
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    OnManipulationEndedRPC();
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    OnManipulationEndedRPC();
                }

                break;
            default:
                break;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Test_exit");
        //if (!isPinching)
        //    return;
        switch (other.tag)
        {
            case "Ceiling":
                //must check thisif(obj.Ceiling)
                if (obj == ObjectType.Ceiling)
                {

                    SetRed();
                }
                break;
            case "Floor":
                //
                if (obj == ObjectType.Floor)
                {
                    SetRed();
                }

                break;
            case "Wall_Left_Right":
                //
                if (obj == ObjectType.Wall)
                {
                    SetRed();
                }

                break;
            case "Wall_Front_Back":
                //
                if (obj == ObjectType.Wall)
                {
                    SetRed();
                }

                break;
            default:
                break;
        }
    }



    [ServerRpc(RequireOwnership = false)]
    private void SetRed()
    {
        Debug.Log("Test_red_RPC");
        SetRedObserverRPC();
    }

    [ObserversRpc(BufferLast = true)]
    private void SetRedObserverRPC()
    {
        
        
            Debug.Log("Test_red_RPC_observer");
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor = Color.red;
            outlineColor.a = 0.4f;
            outline.SetColor("_OutlineColor", outlineColor);

            currentColor = "red";

            ColorPanel.SetActive(false); // set the all panel active when touch green
            UnpinBtn.SetActive(false);
        

    }


    [ServerRpc(RequireOwnership = false)]
<<<<<<< Updated upstream
    private void SetGreen(int objID) {
        SetGreenObserverRPC(objID);
=======
    private void SetGreen()
    {
        Debug.Log("Test_green_RPC");
        //spawnedObjectScript.isSnap = true;
        SetGreenObserverRPC();
>>>>>>> Stashed changes
    }

    [ObserversRpc(BufferLast = true)]
    private void SetGreenObserverRPC( )
    {
        
            Debug.Log("Test_green_RPC_observer");
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor = Color.green;
            outlineColor.a = 0.4f;
            outline.SetColor("_OutlineColor", outlineColor);

            currentColor = "green";

            ColorPanel.SetActive(true); // set the all panel active when touch green
            UnpinBtn.SetActive(true);
        


    }


    [ServerRpc(RequireOwnership = false)]
    public void SetRemoveColor()
    {
        Debug.Log("Test_remove_RPC");
        SetRemoveObserverRPC();
    }

    [ObserversRpc(BufferLast = true)]
    private void SetRemoveObserverRPC()
    {
       
            Debug.Log("Test_remove_RPC_observer");
            Color outlineColor = outline.GetColor("_OutlineColor");
            outlineColor.a = 0.0f;
            outline.SetColor("_OutlineColor", outlineColor);

            currentColor = "noColor";
        

    }


    public void OnManipulationEnded() //give to local click
    {
        OnManipulationEndedRPC();
    }

    [ServerRpc(RequireOwnership = false)]
    public void OnManipulationEndedRPC()
    {
        Debug.Log("Test_manipulation_ended_RPC");
        freezeContraints();
    }

    [ObserversRpc(BufferLast = true)]
    private void freezeContraints()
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
                SetRemoveColor();
            
        }
    }




    public void OnClickedWhenGreen()
    {
        OnClickedWhenGreenRPC();
    }

    [ServerRpc(RequireOwnership = false)]
    public void OnClickedWhenGreenRPC()
    {
        OnClickedWhenGreenOB_RPC();
    }

    [ObserversRpc(BufferLast = true)]
    private void OnClickedWhenGreenOB_RPC( )
    {
        
            if ((currentColor == "green") || (currentColor == "noColor"))
            {
                ColorPanel.SetActive(true);
                UnpinBtn.SetActive(true);
            }
        
    }

    public void Unpin()
    {
        UnPinRPC();
    }
    [ServerRpc(RequireOwnership = false)]
    private void UnPinRPC()
    {
        UnpinOb_RPC();
    }
    [ObserversRpc(BufferLast = true)]
    private void UnpinOb_RPC()
    {
        
        
            rb.constraints = RigidbodyConstraints.None;
            ColorPanel.SetActive(false);
            UnpinBtn.SetActive(false);
        
    }
}
