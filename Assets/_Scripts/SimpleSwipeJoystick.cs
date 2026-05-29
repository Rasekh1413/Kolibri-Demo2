using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleSwipeJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public move_directionscript playerMovement;
    public float radius = 80f;

    private Vector2 touchStartPosition;

    void Start()
    {
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        touchStartPosition = eventData.position;
        UpdateInput(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateInput(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (playerMovement != null)
            playerMovement.ClearMobileInput();
    }

    void UpdateInput(Vector2 currentPosition)
    {
        Vector2 dragDirection = currentPosition - touchStartPosition;
        Vector2 clampedDirection = Vector2.ClampMagnitude(dragDirection, radius);

        if (playerMovement != null)
            playerMovement.SetMobileInput(clampedDirection / radius);
    }
}
