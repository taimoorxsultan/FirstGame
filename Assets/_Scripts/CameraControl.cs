using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControl : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform cameraTarget;

    [Header("Mobile Support")]
    [Tooltip("Drag your UI TouchZone panel here")]
    [SerializeField] private TouchPanel touchZone;

    [Header("Pitch Limits")]
    [SerializeField] private float topClamp = 52f;
    [SerializeField] private float bottomClamp = -52f;

    [Header("Sensitivities")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float touchSensitivity = 0.08f;

    private Vector2 mouseInput;
    private float targetPitch;

    private void Start()
    {
        // Lock cursor on PC desktop builds (ignored on actual mobile hardware)
        if (!Application.isMobilePlatform && SystemInfo.deviceType != DeviceType.Handheld)
        {
            LockCursor();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !Application.isMobilePlatform && SystemInfo.deviceType != DeviceType.Handheld)
        {
            LockCursor();
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Triggered on PC via PlayerInput (Send Messages)
    public void OnLook(InputValue value)
    {
        mouseInput = value.Get<Vector2>();
    }

    private void LateUpdate()
    {
        Vector2 lookInput = Vector2.zero;

        // Priority 1: Check UI TouchZone (Works on iOS Build, Unity Remote, and Editor testing)
        if (touchZone != null && touchZone.TouchDelta != Vector2.zero)
        {
            lookInput = touchZone.TouchDelta * touchSensitivity;
        }
        // Priority 2: Standard Mouse Input (PC)
        else
        {
            lookInput = mouseInput * mouseSensitivity;
        }

        if (lookInput.sqrMagnitude < 0.0001f) return;

        // 1. Rotate Character (Yaw)
        transform.Rotate(Vector3.up * lookInput.x);

        // 2. Rotate Camera Target (Pitch)
        targetPitch -= lookInput.y;
        targetPitch = Mathf.Clamp(targetPitch, bottomClamp, topClamp);

        if (cameraTarget != null)
        {
            cameraTarget.localRotation = Quaternion.Euler(targetPitch, 0f, 0f);
        }

        mouseInput = Vector2.zero;
    }
}