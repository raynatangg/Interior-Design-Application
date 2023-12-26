using UnityEngine;

public class ObjectSnap : MonoBehaviour
{
    private bool isDragging = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Start dragging the object
            isDragging = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            // Stop dragging and snap to ceiling
            isDragging = false;
            //SnapToCeilingIfClose();
        }

        if (isDragging)
        {
            // While dragging, move the object with the mouse
            MoveObjectWithMouse();
        }
    }

    

    void MoveObjectWithMouse()
    {
        // Get the mouse position in the world space
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, LayerMask.GetMask("Ceiling")))
        {
            transform.position = hit.point;
        }
    }

    //void SnapToCeilingIfClose()
    //{
    //    // Raycast to find the ceiling layer
    //    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    //    RaycastHit hit;

    //    if (Physics.Raycast(ray, out hit, Mathf.Infinity, LayerMask.GetMask("Ceiling")))
    //    {
    //        // Attach to the ceiling position
    //        transform.position = hit.point;
    //    }
    //}
}