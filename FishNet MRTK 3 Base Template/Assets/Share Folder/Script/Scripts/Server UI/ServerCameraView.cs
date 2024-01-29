using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ServerCameraView : MonoBehaviour
{
    #region Singleton Declaration
    private static ServerCameraView _Instance;
    public static ServerCameraView Instance
    {
        get
        {
            if (!_Instance)
                _Instance = FindObjectOfType<ServerCameraView>();

            return _Instance;
        }
    }

    #endregion

    private Vector3 defaultCameraPos;
    private Quaternion defaultCameraRot;

    private Transform customCameraTransform;

    private void Awake()
    {
        defaultCameraPos = Camera.main.transform.position;
        defaultCameraRot = Camera.main.transform.rotation;
    }

    public void ResetCameraViewToDefault()
    {
        customCameraTransform = null;
        Camera.main.transform.position = defaultCameraPos;
        Camera.main.transform.rotation = defaultCameraRot;
    }

    public void SetCameraView(Transform transform)
    {
        customCameraTransform = transform;
    }

    public Transform GetCurrentCameraViewTransform()
    {
        return customCameraTransform;
    }

    private void Update()
    {
        if (customCameraTransform != null)
            Camera.main.transform.SetPositionAndRotation(customCameraTransform.position, customCameraTransform.rotation);
    }
}
