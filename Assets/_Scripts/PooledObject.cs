using UnityEngine;
using System.Collections;

public class PooledObject : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float speed = 50f;

    private void OnEnable()
    {
        // Start the timer every time the object is pulled/activated from the pool
        StartCoroutine(DeactivateRoutine());
    }

    private void Update()
    {
        // Move forward continuously while active
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private IEnumerator DeactivateRoutine()
    {
        yield return new WaitForSeconds(lifeTime);

        // Instead of destroying, just turn it off so the pool can reuse it
        gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Instantly deactivate on impact with walls or targets
        gameObject.SetActive(false);
    }
}