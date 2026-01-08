using UnityEngine;
using YoyoPVP.Combat;

namespace YoyoPVP.Enemy
{
    /// <summary>
    /// Abstract base class for all enemies.
    /// Provides common functionality like health, targeting, and base movement.
    /// </summary>
    [RequireComponent(typeof(DamageSystem))]
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class BaseEnemy : MonoBehaviour
    {
        [Header("Base Enemy Settings")]
        [SerializeField] protected float moveSpeed = 2f;
        [SerializeField] protected float detectionRange = 10f;
        [SerializeField] protected float attackRange = 1.5f;
        [SerializeField] protected float attackCooldown = 2f;
        [SerializeField] protected float attackDamage = 10f;

        protected DamageSystem healthSystem;
        protected Rigidbody2D rb;
        protected Transform playerTransform;
        protected float lastAttackTime;
        protected bool isActive = true;

        protected virtual void Awake()
        {
            healthSystem = GetComponent<DamageSystem>();
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            // Find player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }

            // Subscribe to death event
            healthSystem.OnDeath += OnDeath;
        }

        protected virtual void OnDestroy()
        {
            if (healthSystem != null)
            {
                healthSystem.OnDeath -= OnDeath;
            }
        }

        protected virtual void Update()
        {
            if (!isActive || playerTransform == null) return;

            float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

            if (distanceToPlayer <= detectionRange)
            {
                if (distanceToPlayer <= attackRange && CanAttack())
                {
                    Attack();
                }
                else if (distanceToPlayer > attackRange)
                {
                    MoveTowardsPlayer();
                }
            }
            else
            {
                Idle();
            }
        }

        protected virtual void MoveTowardsPlayer()
        {
            if (playerTransform == null) return;

            Vector2 direction = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;

            // Face the player
            if (direction.x != 0)
            {
                transform.localScale = new Vector3(Mathf.Sign(direction.x), 1, 1);
            }
        }

        protected virtual void Idle()
        {
            rb.linearVelocity = Vector2.zero;
        }

        protected virtual bool CanAttack()
        {
            return Time.time >= lastAttackTime + attackCooldown;
        }

        /// <summary>
        /// Override this to implement specific attack behavior.
        /// </summary>
        protected abstract void Attack();

        protected virtual void OnDeath()
        {
            isActive = false;
            rb.linearVelocity = Vector2.zero;
            
            // Spawn effects, drop items, etc.
            Debug.Log($"Enemy {gameObject.name} defeated!");
        }

        /// <summary>
        /// Sets the player reference for targeting.
        /// </summary>
        public void SetTarget(Transform target)
        {
            playerTransform = target;
        }

        /// <summary>
        /// Gets the distance to the player.
        /// </summary>
        public float GetDistanceToPlayer()
        {
            if (playerTransform == null) return float.MaxValue;
            return Vector2.Distance(transform.position, playerTransform.position);
        }

        private void OnDrawGizmosSelected()
        {
            // Draw detection range
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            // Draw attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
