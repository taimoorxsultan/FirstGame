using UnityEngine;

public class AimTarget : MonoBehaviour
{
    public Transform aimTargetTransform;
    public float defaultDistance = 10f;
    public LayerMask layerMask;
    [Tooltip("Pulls the target slightly away from walls toward the camera to prevent clipping")]
    public float surfaceOffset = 0.2f;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate() // Changed to LateUpdate to sync smoothly with camera movement
    {
        if (aimTargetTransform == null || mainCamera == null) return;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hitInfo, 100f, layerMask))
        {
            // Place target at hit point, but push it slightly back along the ray direction toward the camera
            Vector3 targetPos = hitInfo.point + (ray.direction * -surfaceOffset);
            aimTargetTransform.position = targetPos;
        }
        else
        {
            aimTargetTransform.position = ray.GetPoint(defaultDistance);
        }
    }
}