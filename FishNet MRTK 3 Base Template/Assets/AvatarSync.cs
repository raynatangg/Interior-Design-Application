using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class AvatarSync : NetworkBehaviour
{
    public GameObject cameraTransform;

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!IsOwner)
        {
            return;
        }
        cameraTransform = Camera.main.gameObject;
        //  mainCamera_Rig = GameObject.FindWithTag("XR_Rig");
        //   mainCamera = Camera.main.gameObject;

        if (IsOwner)
        {
            // mainCamera_Rig.transform.position = transform.position;
        }
    }


    void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        // Sync the avatar's position with the camera's position
        transform.position = cameraTransform.transform.position;
        //transform.position = new Vector3(cameraTransform.transform.position.x, (cameraTransform.transform.position.y - .5f), cameraTransform.transform.position.z);

        // Optionally, sync the avatar's rotation with the camera's rotation
        // Comment out the next line if you want to maintain the original rotation of the avatar
        transform.rotation = cameraTransform.transform.rotation;
    }
}
