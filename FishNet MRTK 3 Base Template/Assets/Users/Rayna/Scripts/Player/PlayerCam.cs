using UnityEngine;
using FishNet.Object;

public class PlayerCam : NetworkBehaviour
{
    [SerializeField]
    private GameObject mainCamera_Rig;

    GameObject mainCamera;
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!IsOwner)
        {
            return;
        }
        mainCamera_Rig = GameObject.FindWithTag("XR_Rig") ;
        mainCamera = Camera.main.gameObject;

        if (IsOwner)
        {
            mainCamera_Rig.transform.position = transform.position;
        }
    }


    private void LateUpdate() {


        if (IsOwner)
        {
            transform.position = mainCamera.transform.position;
        }

    }
}
