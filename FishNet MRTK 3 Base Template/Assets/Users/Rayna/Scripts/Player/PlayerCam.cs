using UnityEngine;
using FishNet.Object;

public class PlayerCam : NetworkBehaviour
{
    private GameObject mainCamera_Rig;
    private GameObject mainCamera;

    [SerializeField] PlayerScript playerScript;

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
    }

    private void LateUpdate() {
       
        if (!playerScript.isSpectator && IsOwner)
        {
            transform.position = mainCamera.transform.position;
        }
    }
}
