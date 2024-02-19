using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSpectateMode : MonoBehaviour
{
    [Header("Look Sensitivity")]
    public float sensX;
    public float sensY;

    [Header("Clamping")]
    public float minY;
    public float maxY;

    [Header("Spectator")]
    public float spectatorMoveSpeed;

    private float rotX;
    private float rotY;

    //public bool isSpectator;
    [SerializeField] PlayerScript playerScript;

    public Camera mainCamera;
    public GameObject Modeling;
    public Transform InitialPos;

    public void SpectateStart()
    {
        //lock the cursor to the middle of the screen
#if UNITY_EDITOR || UNITY_WSA

        mainCamera.enabled = true;

#endif
        //Cursor.lockState = CursorLockMode.Locked;
        Debug.Log("We here!");
    }

    public void InitialPosition()
    {
        transform.position = InitialPos.position;
        transform.rotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));

        Modeling.SetActive(false);
    }



    void LateUpdate()
    {
        //get the mouse movement inputs
        rotX += Input.GetAxis("Mouse X") * sensX;
        rotY += Input.GetAxis("Mouse Y") * sensY;

        //clamp the vertical rotation
        rotY = Mathf.Clamp(rotY, minY, maxY);

        //Are we spectating?
        if (playerScript.isSpectator)
        {
            ////rotate the cam vertically
            //transform.rotation = Quaternion.Euler(-rotY, rotX, 0);

            ////the movement
            //float x = Input.GetAxis("Horizontal");
            //float z = Input.GetAxis("Vertical");
            //float y = 0;

            //if (Input.GetKey(KeyCode.E))
            //    y = 2;
            //else if (Input.GetKey(KeyCode.Q))
            //    y = -2;

            //Vector3 dir = transform.right * x + transform.up * y + transform.forward * z;
            //transform.position += dir * spectatorMoveSpeed * Time.deltaTime;
        }
        else
        {

        }
    }
}
