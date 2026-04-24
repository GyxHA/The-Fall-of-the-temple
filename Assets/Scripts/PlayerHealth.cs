using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float CurrentHealth { get; private set; }

    public UnityEvent<float, float> onHealthChanged;
    public UnityEvent onDeath;

    void Start()
    {
        CurrentHealth = maxHealth;
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(float amount)
    {
        if (CurrentHealth <= 0f) return;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);
        CameraShake.Instance?.Shake(0.2f, 0.15f);
        if (CurrentHealth <= 0f) Die();
    }

    public void Heal(float amount)
    {
        if (CurrentHealth <= 0f) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        onDeath?.Invoke();
        GameManager.Instance.TriggerGameOver();
    }
}
