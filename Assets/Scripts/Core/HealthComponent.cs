using UnityEngine;
using UnityEngine.Events;

namespace ParryDemo
{
    public class HealthComponent : MonoBehaviour
    {
        [Header("Health")]
        public float maxHealth = 100f;
        public float currentHealth;

        [Header("Visual Feedback")]
        public SpriteRenderer spriteRenderer;
        public Color damageFlashColor = Color.red;
        public Color parryStunColor = Color.yellow;
        public float flashDuration = 0.15f;

        [Header("Events")]
        public UnityEvent OnDeath;
        public UnityEvent<float> OnDamageTaken;
        public UnityEvent<float, float> OnHealthChanged; // current, max

        private Color _originalColor;

        private void Awake()
        {
            // UnityEvents can be null when created via AddComponent at runtime
            OnDeath ??= new UnityEvent();
            OnDamageTaken ??= new UnityEvent<float>();
            OnHealthChanged ??= new UnityEvent<float, float>();

            currentHealth = maxHealth;
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                _originalColor = spriteRenderer.color;
        }

        public void TakeDamage(float damage)
        {
            if (currentHealth <= 0) return;

            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);

            OnDamageTaken?.Invoke(damage);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0)
            {
                OnDeath?.Invoke();
            }
        }

        public void FlashColor(Color flashColor)
        {
            if (spriteRenderer == null) return;
            StopAllCoroutines();
            StartCoroutine(FlashRoutine(flashColor));
        }

        private System.Collections.IEnumerator FlashRoutine(Color flashColor)
        {
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = _originalColor;
        }

        public bool IsDead => currentHealth <= 0;

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}
