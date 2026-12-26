using UnityEngine;
using UnityEngine.EventSystems;

public class FieldTouchObj : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        DragMgr.instance.Press(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        DragMgr.instance.Drag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        DragMgr.instance.Release(eventData);
    }
}
