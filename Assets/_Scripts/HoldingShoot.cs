using UnityEngine;
using UnityEngine.EventSystems;

public class HoldingShoot  : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private RaycastShooting shootingScript;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (shootingScript != null)
        {
            shootingScript.OnPointerDownShoot();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (shootingScript != null)
        {
            shootingScript.OnPointerUpShoot();
        }
    }
}