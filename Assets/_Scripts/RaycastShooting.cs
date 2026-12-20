using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastShooting : MonoBehaviour
{
    [Header("Gun Settings")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float fireRate = 0.1f;
    [SerializeField] private float range = 100f;
    [SerializeField] private float tracerSpeed = 120f;
    [SerializeField] private Camera fpsCam;

    [Header("Ammo & Reserve Settings")]
    [SerializeField] private int magCapacity = 30;
    [SerializeField] private int maxReserveAmmo = 150;
    private int currentMagAmmo;
    private int currentReserveAmmo;
    private bool isReloading = false;

    private List<GameObject> currentMagBullets = new List<GameObject>();

    [Header("References & Prefabs")]
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Animator gunAnimator;
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private InputActionReference reloadAction;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gunShotSound;
    [SerializeField] private AudioClip reloadSound;

    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;

    private float nextTimeToFire = 0f;
    private bool isMobileHoldingShoot = false;

    private void Start()
    {
        currentMagAmmo = magCapacity;
        currentReserveAmmo = maxReserveAmmo;
        if (fpsCam == null) fpsCam = Camera.main;
    }

    private void OnEnable()
    {
        if (shootAction != null) shootAction.action.Enable();
        if (reloadAction != null) reloadAction.action.Enable();
    }

    private void OnDisable()
    {
        if (shootAction != null) shootAction.action.Disable();
        if (reloadAction != null) reloadAction.action.Disable();
    }

    private void Update()
    {
        if (isReloading) return;

        bool manualReloadPressed = (reloadAction != null && reloadAction.action.WasPressedThisFrame());
        bool emptyMagAutoReload = (currentMagAmmo <= 0 && currentReserveAmmo > 0);

        if ((manualReloadPressed || emptyMagAutoReload) && currentMagAmmo < magCapacity && currentReserveAmmo > 0)
        {
            StartCoroutine(ReloadRoutine());
            return;
        }

        bool isHoldingInput = (shootAction != null && shootAction.action.IsPressed());
        bool isHoldingShoot = isHoldingInput || isMobileHoldingShoot;

        if (isHoldingShoot && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
        else
        {
            if (gunAnimator != null)
            {
                gunAnimator.SetBool("IsFiring", false);
            }
        }
    }

    public void Shoot()
    {
        if (currentMagAmmo <= 0 || isReloading) return;

        currentMagAmmo--;

        if (gunAnimator != null)
        {
            gunAnimator.SetBool("IsFiring", true);
        }

        if (muzzleFlash != null) muzzleFlash.Play();
        if (audioSource != null && gunShotSound != null)
        {
            audioSource.PlayOneShot(gunShotSound);
        }

        Camera cam = fpsCam != null ? fpsCam : Camera.main;
        if (cam == null) return;

        // 1. Cast ray from center of screen
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        // End point defaults to max range if nothing is hit
        Vector3 rayEndPoint = ray.GetPoint(range);

        if (Physics.Raycast(ray, out hit, range))
        {
            rayEndPoint = hit.point;
        }

        // 2. Pass exact start (muzzle) and end (ray hit) to BulletRouter
        if (bulletPrefab != null && muzzlePoint != null)
        {
            GameObject newBullet = Instantiate(bulletPrefab, muzzlePoint.position, Quaternion.identity);
            currentMagBullets.Add(newBullet);

            BulletRouter router = newBullet.GetComponent<BulletRouter>();
            if (router != null)
            {
                router.Initialize(muzzlePoint.position, rayEndPoint, tracerSpeed);
            }
        }
    }

    private IEnumerator ReloadRoutine()
    {
        if (currentReserveAmmo <= 0 || currentMagAmmo >= magCapacity) yield break;

        isReloading = true;

        if (gunAnimator != null)
        {
            gunAnimator.SetBool("IsFiring", false);
            gunAnimator.SetTrigger("Reload");
        }

        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }

        currentMagBullets.RemoveAll(b => b == null);
        foreach (GameObject bullet in currentMagBullets)
        {
            Destroy(bullet);
        }
        currentMagBullets.Clear();

        yield return new WaitForSeconds(2f);

        int ammoNeeded = magCapacity - currentMagAmmo;

        if (currentReserveAmmo >= ammoNeeded)
        {
            currentReserveAmmo -= ammoNeeded;
            currentMagAmmo = magCapacity;
        }
        else
        {
            currentMagAmmo += currentReserveAmmo;
            currentReserveAmmo = 0;
        }

        isReloading = false;
    }

    public int GetCurrentMagAmmo() => currentMagAmmo;
    public int GetCurrentReserveAmmo() => currentReserveAmmo;

    public void ManualReload()
    {
        if (!isReloading && currentMagAmmo < magCapacity && currentReserveAmmo > 0)
        {
            StartCoroutine(ReloadRoutine());
        }
    }

    public void OnPointerDownShoot() => isMobileHoldingShoot = true;
    public void OnPointerUpShoot() => isMobileHoldingShoot = false;
}