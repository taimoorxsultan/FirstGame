using UnityEngine;
using UnityEngine.EventSystems;

public class TouchPanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [HideInInspector] public Vector2 TouchDelta { get; private set; }

    private Vector2 lastPosition;
    private bool isDragging;

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        lastPosition = eventData.position;
        TouchDelta = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDragging)
        {
            TouchDelta = eventData.position - lastPosition;
            lastPosition = eventData.position;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        TouchDelta = Vector2.zero;
    }

    private void LateUpdate()
    {
        // Reset delta frame-by-frame if finger stops moving
        if (!isDragging)
        {
            TouchDelta = Vector2.zero;
        }
    }
}