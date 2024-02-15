using UnityEngine;
using FishNet.Object;
using System.Collections.Generic;

public class PlayerCam : NetworkBehaviour
{
   
    private GameObject mainCamera_Rig;

    private GameObject mainCamera;

    [SerializeField] PlayerScript playerScript;

    //private Transform localMainCamera;

    //[Header("Hands")]
    //public bool showHands;
    //public GameObject rightHand;
    //public GameObject leftHand;
    ////[SerializeField] PlayerHandMechanics playerHandMechanics;

    //[Header("Avatar")]
    ////[SerializeField] private List<AvatarMeshMaterialProperties> avatarMeshMaterialProperties;
    //[SerializeField] private Transform head;

    //[Header("Rotation Options")]
    //[SerializeField] private float yRotationRange = 30f;
    //[SerializeField] private float xzRotationRange = 30f;

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!IsOwner)
        {
            return;
        }
        mainCamera_Rig = GameObject.FindWithTag("XR_Rig");
        mainCamera = Camera.main.gameObject;

        if (IsOwner)
        {
            mainCamera_Rig.transform.position = transform.position;
        }

        //if (IsOwner)
        //{
        //    localMainCamera = Camera.main.transform;
        //}
    }


    private void LateUpdate() {
        //transform.position = localMainCamera.position;

        //Vector3 projectedHeadForward = Vector3.ProjectOnPlane(localMainCamera.forward, transform.up);

        //if (projectedHeadForward == Vector3.zero)
        //    return;

        //float forwardAngleDiff = Vector3.SignedAngle(transform.forward, projectedHeadForward, transform.up);
        //if (Mathf.Abs(forwardAngleDiff) > yRotationRange)
        //{
        //    float torsoAngleToRotate = (Mathf.Sign(forwardAngleDiff) > 0) ? (forwardAngleDiff - yRotationRange) : (forwardAngleDiff + yRotationRange);
        //    transform.rotation = Quaternion.AngleAxis(torsoAngleToRotate, transform.up) * transform.rotation;
        //}

        //Vector3 upAngleAxis = Vector3.Cross(transform.up, localMainCamera.up);
        //float upAngleDiff = Vector3.SignedAngle(transform.up, localMainCamera.up, upAngleAxis);

        //if (Mathf.Abs(upAngleDiff) > xzRotationRange)
        //{
        //    head.rotation = Quaternion.AngleAxis(xzRotationRange - upAngleDiff, upAngleAxis) * localMainCamera.rotation;
        //}
        //else
        //{
        //    head.rotation = localMainCamera.rotation;
        //}

        if (!playerScript.isSpectator && IsOwner)
        {
            transform.position = mainCamera.transform.position;
        }

    }
}
