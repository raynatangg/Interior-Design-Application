using UnityEngine;
using FishNet.Object;

public class PlayerCam : NetworkBehaviour
{
    [SerializeField]
    private Camera mainCamera;
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!base.IsOwner)
        {
            return;
        }
        else
        {
            
            mainCamera = Camera.main;
            if(mainCamera != null )
            {
                mainCamera.transform.position = transform.position;
            }
            
        }
    }


    private void Update() {
        transform.position = Camera.main.transform.position;
       // transform.SetPositionAndRotation(_cameraTransform.position, _cameraTransform.rotation);
    }
}
