using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraAim : MonoBehaviour
{
    [Header("Cinemachine Cameras")]
    [SerializeField] private CinemachineCamera defaultCam;
    [SerializeField] private CinemachineCamera aimCam;

    [Header("Priority Values")]
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 10;

    [Header("Aiming State")]
    public bool IsAiming { get; private set; }

    private void Start()
    {
        if (defaultCam != null) defaultCam.Priority.Value = activePriority;
        if (aimCam != null) aimCam.Priority.Value = inactivePriority;
    }

    private void Update()
    {
        // PC Input: Hold Right Click to Scope
        if (Mouse.current != null)
        {
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                StartAiming();
            }
            else if (Mouse.current.rightButton.wasReleasedThisFrame)
            {
                StopAiming();
            }
        }
    }

    // Call this method from your Mobile UI Button (On Click)
    public void ToggleScopeMobile()
    {
        if (IsAiming)
        {
            StopAiming();
        }
        else
        {
            StartAiming();
        }
    }

    public void StartAiming()
    {
        IsAiming = true;
        if (aimCam != null) aimCam.Priority.Value = activePriority;
    }

    public void StopAiming()
    {
        IsAiming = false;
        if (aimCam != null) aimCam.Priority.Value = inactivePriority;
    }
}