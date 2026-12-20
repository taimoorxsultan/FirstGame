using UnityEngine;

public class BulletRouter : MonoBehaviour
{
    [Header("Impact Effect")]
    [SerializeField] private GameObject hitEffectPrefab;

    private Vector3 startPosition;
    private Vector3 endPosition;
    private Vector3 moveDirection;
    private float speed = 120f;
    private float totalDistance;
    private float distanceTraveled;
    private bool isInitialized = false;
    private bool hasReachedEnd = false;

    public void Initialize(Vector3 startPoint, Vector3 endPoint, float travelSpeed)
    {
        startPosition = startPoint;
        endPosition = endPoint;
        speed = travelSpeed;

        transform.position = startPosition;
        distanceTraveled = 0f;
        hasReachedEnd = false;

        SetVisualsActive(true);

        Vector3 offset = endPosition - startPosition;
        totalDistance = offset.magnitude;

        if (totalDistance > 0.001f)
        {
            moveDirection = offset / totalDistance;
            transform.rotation = Quaternion.LookRotation(moveDirection);
        }
        else
        {
            moveDirection = transform.forward;
            OnImpact();
        }

        isInitialized = true;
    }

    private void Update()
    {
        if (!isInitialized || hasReachedEnd) return;

        float step = speed * Time.deltaTime;
        distanceTraveled += step;

        if (distanceTraveled >= totalDistance)
        {
            OnImpact();
        }
        else
        {
            transform.position += moveDirection * step;
        }
    }

    private void OnImpact()
    {
        transform.position = endPosition;
        hasReachedEnd = true;
        SetVisualsActive(false);

        if (hitEffectPrefab != null)
        {
            Quaternion hitRotation = moveDirection.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(-moveDirection)
                : Quaternion.identity;

            Instantiate(hitEffectPrefab, endPosition, hitRotation);
        }
    }

    private void SetVisualsActive(bool active)
    {
        foreach (Renderer rend in GetComponentsInChildren<Renderer>(true))
        {
            rend.enabled = active;
        }

        foreach (TrailRenderer trail in GetComponentsInChildren<TrailRenderer>(true))
        {
            trail.emitting = active;
        }
    }
}