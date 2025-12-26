using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum DragActionEnum
{
    None,
    Dragging,
    Move,
    Drop
}

public class DragHandler : MonoBehaviour
{
    [SerializeField]
    private MonoBehaviour  objControl;

    private IDragObject _objControl {get => objControl as IDragObject;}
    private Vector3 offset;
    public bool dragging = false;

    void OnMouseDown()
    {
        _objControl.NotifyDrag(DragActionEnum.Dragging);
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
            _objControl.NotifyDrag(DragActionEnum.Move);
        }
    }

    void OnMouseUp()
    {
        _objControl.NotifyDrag(DragActionEnum.Drop);
        dragging = false;
    }
}
