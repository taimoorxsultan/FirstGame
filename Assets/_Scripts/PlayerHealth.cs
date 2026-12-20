using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    private bool isDead = false;

    [Header("UI & References")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private Gradient healthGradient;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Events")]
    public UnityEvent onPlayerDeath;

    private PlayerInput playerInput;

    private void Start()
    {
        // Ensure normal game speed on start/respawn
        Time.timeScale = 1f;
        currentHealth = maxHealth;
        isDead = false;

        playerInput = GetComponent<PlayerInput>();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = 1f;
            healthSlider.value = 1f;
        }

        UpdateBarColor(1f);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        float normalized = currentHealth / maxHealth;

        if (healthSlider != null)
        {
            healthSlider.value = normalized;
            UpdateBarColor(normalized);
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        float normalized = currentHealth / maxHealth;

        if (healthSlider != null)
        {
            healthSlider.value = normalized;
            UpdateBarColor(normalized);
        }
    }

    private void UpdateBarColor(float normalizedHealth)
    {
        if (fillImage != null && healthGradient != null)
        {
            fillImage.color = healthGradient.Evaluate(normalizedHealth);
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // 1. Freeze gameplay, physics, and enemy AI instantly
        Time.timeScale = 0f;

        // 2. Switch Input System to UI mode so Starter Assets stops locking the cursor
        if (playerInput != null)
        {
            playerInput.SwitchCurrentActionMap("UI");
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        onPlayerDeath?.Invoke();
    }

    public void Respawn()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public float GetCurrentHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;
    public bool IsDead() => isDead;
}