using UnityEngine;
using YoyoPVP.Combat;

namespace YoyoPVP.Enemy
{
    /// <summary>
    /// Basic enemy type with simple melee attack pattern.
    /// Slow movement, straightforward attack.
    /// </summary>
    public class BasicEnemy : BaseEnemy
    {
        [Header("Basic Enemy Settings")]
        [SerializeField] private float lungeSpeed = 8f;
        [SerializeField] private float lungeDuration = 0.3f;
        [SerializeField] private float attackWindup = 0.5f;

        private bool isLunging;
        private bool isWindingUp;
        private float lungeTimer;
        private float windupTimer;
        private Vector2 lungeDirection;

        protected override void Awake()
        {
            base.Awake();
            
            // Set default values for basic enemy
            moveSpeed = 2f;
            attackRange = 2f;
            attackCooldown = 2.5f;
            attackDamage = 15f;
        }

        protected override void Update()
        {
            if (!isActive) return;

            // Handle windup
            if (isWindingUp)
            {
                windupTimer -= Time.deltaTime;
                rb.linearVelocity = Vector2.zero;

                if (windupTimer <= 0)
                {
                    ExecuteLunge();
                }
                return;
            }

            // Handle lunge
            if (isLunging)
            {
                lungeTimer -= Time.deltaTime;
                rb.linearVelocity = lungeDirection * lungeSpeed;

                if (lungeTimer <= 0)
                {
                    isLunging = false;
                    rb.linearVelocity = Vector2.zero;
                }
                return;
            }

            base.Update();
        }

        protected override void Attack()
        {
            lastAttackTime = Time.time;
            
            // Start windup
            isWindingUp = true;
            windupTimer = attackWindup;

            if (playerTransform != null)
            {
                lungeDirection = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            }

            Debug.Log("Basic Enemy winding up attack...");
        }

        private void ExecuteLunge()
        {
            isWindingUp = false;
            isLunging = true;
            lungeTimer = lungeDuration;

            Debug.Log("Basic Enemy lunging!");
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Deal damage on contact during lunge
            if (isLunging && collision.gameObject.CompareTag("Player"))
            {
                DamageSystem playerHealth = collision.gameObject.GetComponent<DamageSystem>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                    Debug.Log($"Basic Enemy hit player for {attackDamage} damage!");
                }
                
                isLunging = false;
                rb.linearVelocity = Vector2.zero;
            }
        }

        protected override void OnDeath()
        {
            base.OnDeath();
            
            // Could spawn particles, play sound, etc.
            // For MVP, just destroy after short delay
        }
    }
}
