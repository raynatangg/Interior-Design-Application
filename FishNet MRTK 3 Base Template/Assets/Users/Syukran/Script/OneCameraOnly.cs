using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OneCameraOnly : MonoBehaviour
{
    public Camera mainCamera; // Reference to the camera you want to activate
    public Transform InitialPos;

    //public bool isSpectate;
    [SerializeField] PlayerScript playerScript;

    void Start()
    {
        // Disable all cameras except the main camera
        DisableAllCameras();

        mainCamera.enabled = true;

    }

    public void InitialPosition()
    {
        transform.position = InitialPos.position;
        transform.rotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));
    }

    void DisableAllCameras()
    {
        Camera[] allCameras = Camera.allCameras;

        foreach (Camera camera in allCameras)
        {
            // Disable all cameras except the main camera
            if (camera != mainCamera)
            {
                camera.enabled = false;
            }
        }
    }
}
