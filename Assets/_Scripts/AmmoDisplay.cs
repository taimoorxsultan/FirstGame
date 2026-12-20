using UnityEngine;
using TMPro; // Required for TextMeshPro

public class AmmoDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RaycastShooting playerShootingScript; // Drag your gun object here
    [SerializeField] private TextMeshProUGUI ammoText;           // Drag your UI TextMeshPro component here

    private void Update()
    {
        if (playerShootingScript != null && ammoText != null)
        {
            // Get the live counts from your shooting script
            int currentMag = playerShootingScript.GetCurrentMagAmmo();
            int currentReserve = playerShootingScript.GetCurrentReserveAmmo();

            // Display them in a clean shooter format (e.g., "30 / 150")
            ammoText.text = $"Ammo\n{currentMag} / {currentReserve}";
        }
    }
}