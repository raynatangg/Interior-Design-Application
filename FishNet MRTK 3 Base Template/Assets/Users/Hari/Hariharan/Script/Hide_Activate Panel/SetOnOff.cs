using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetOnOff : NetworkBehaviour // to activate or deactivate when needed - works both way
{
    [SerializeField]
    private GameObject onOff;

    private NetworkObject networkObject;

    private void Start()
    {
        networkObject = GetComponentInParent<NetworkObject>();
    }

    public void SetOnOffObject()
    {
        setOnOffRPC(networkObject.ObjectId);
    }

    [ServerRpc(RequireOwnership = false)]
    private void setOnOffRPC(int objID)
    {
        SetOnOff_ObRPC(objID);
    }

    [ObserversRpc(BufferLast = true)]
    private void SetOnOff_ObRPC(int objID)
    {
        if (networkObject.ObjectId == objID)
        {
            onOff.SetActive(!onOff.activeSelf);
        }
    }
}
