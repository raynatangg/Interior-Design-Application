using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : NetworkBehaviour
{
    [SerializeField]
    private GameObject mainCamera;

    public override void OnStartClient() // so dont override other cameras
    {
        base.OnStartClient();

        if (!IsOwner) return;

        mainCamera = GameObject.FindWithTag("MainCamera");

        mainCamera.transform.position = transform.position;
        //transform.position = mainCamera.transform.position;
    }

    private void LateUpdate()
    {
        if (IsOwner)
        {
            transform.position = mainCamera.transform.position;
        }

    }
}
