using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DragHandler : MonoBehaviour
{
    private Vector3 offset;
    private bool dragging = false;

    void OnMouseDown()
    {
        Debug.Log("Pick up");
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dragging = true;
    }

    void OnMouseDrag()
    {
        if (dragging)
        {
            Vector3 newPos = Camera.main.ScreenToWorldPoint(Input.mousePosition) + offset;
            newPos.z = 0;
            transform.position = newPos;
        }
    }

    void OnMouseUp()
    {
        dragging = false;
    }
}
