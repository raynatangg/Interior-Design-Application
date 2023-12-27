using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjSnapping : MonoBehaviour
{
    //private bool isDragging = false;

    //void Update()
    //{
    //    if (Input.GetMouseButtonDown(0))
    //    {
    //        // Start dragging the object
    //        isDragging = true;
    //    }

    //    if (Input.GetMouseButtonUp(0))
    //    {
    //        // Stop dragging and snap to ceiling
    //        isDragging = false;
    //        //SnapToCeilingIfClose();
    //    }

    //    if (isDragging)
    //    {
    //        // While dragging, move the object with the mouse
    //        MoveObjectWithMouse();
    //    }
    //}



    public void MoveObjectWithMouse()
    {
        GameObject objWithTag = GameObject.FindWithTag("AttachTransform_Tip");

        // Get the mouse position in the world space
        Ray ray = Camera.main.ScreenPointToRay(objWithTag.transform.position);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, LayerMask.GetMask("Ceiling")))
        {
            transform.position = hit.point;
        }
    }

}
