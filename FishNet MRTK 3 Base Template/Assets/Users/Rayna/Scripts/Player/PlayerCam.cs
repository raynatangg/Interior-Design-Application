using UnityEngine;
using FishNet.Object;

public class PlayerCam : NetworkBehaviour
{
    [SerializeField]
    private Transform _cameraTransform;
    public override void OnStartClient()
    {
        base.OnStartClient();
        if (!base.IsOwner)
        {
            return;
        }
        else
        {
            if (_cameraTransform == null)
                _cameraTransform = Camera.main.transform;
        }
    }


    private void Update() {
        transform.SetPositionAndRotation(_cameraTransform.position, _cameraTransform.rotation);
    }
}
