using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : NetworkBehaviour
{
    [SerializeField]
    private GameObject mainCamera;

    public override void OnStartClient() 
    {
        base.OnStartClient();

        if (!IsOwner) return;

        mainCamera = GameObject.FindWithTag("MainCamera");

        mainCamera.transform.position = transform.position;
    }

    private void LateUpdate()
    {
        if (IsOwner)
        {
            transform.position = mainCamera.transform.position;
        }

    }
}
