using UnityEngine;
using System;

namespace YoyoPVP.Combat
{
    /// <summary>
    /// Universal health and damage system.
    /// Works for both player and enemies.
    /// </summary>
    public class DamageSystem : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        [SerializeField] private bool isInvulnerable = false;

        [Header("Visual Feedback")]
        [SerializeField] private float flashDuration = 0.1f;
        [SerializeField] private Color damageFlashColor = Color.red;
        
        private SpriteRenderer spriteRenderer;
        private Color originalColor;
        private float flashTimer;

        // Events
        public event Action<float, float> OnHealthChanged; // current, max
        public event Action OnDeath;
        public event Action<float> OnDamageTaken;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead => currentHealth <= 0;

        private void Awake()
        {
            currentHealth = maxHealth;
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
        }

        private void Update()
        {
            // Handle damage flash
            if (flashTimer > 0)
            {
                flashTimer -= Time.deltaTime;
                if (flashTimer <= 0 && spriteRenderer != null)
                {
                    spriteRenderer.color = originalColor;
                }
            }
        }

        /// <summary>
        /// Deal damage to this entity.
        /// </summary>
        public void TakeDamage(float damage)
        {
            if (isInvulnerable || IsDead) return;

            currentHealth -= damage;
            currentHealth = Mathf.Max(0, currentHealth);

            OnDamageTaken?.Invoke(damage);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            // Visual feedback
            if (spriteRenderer != null)
            {
                spriteRenderer.color = damageFlashColor;
                flashTimer = flashDuration;
            }

            Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{maxHealth}");

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// Heal this entity.
        /// </summary>
        public void Heal(float amount)
        {
            if (IsDead) return;

            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);

            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        /// <summary>
        /// Set invulnerability state.
        /// </summary>
        public void SetInvulnerable(bool invulnerable)
        {
            isInvulnerable = invulnerable;
        }

        /// <summary>
        /// Reset health to max.
        /// </summary>
        public void ResetHealth()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private void Die()
        {
            Debug.Log($"{gameObject.name} has died!");
            OnDeath?.Invoke();

            // Default behavior - can be overridden by listeners
            if (gameObject.CompareTag("Enemy"))
            {
                Destroy(gameObject, 0.1f);
            }
        }
    }
}
