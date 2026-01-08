using UnityEngine;
using YoyoPVP.Combat;

namespace YoyoPVP.Player
{
    /// <summary>
    /// Core yoyo mechanics controller.
    /// Handles cursor tracking, attacks (spike/charge), and string physics.
    /// </summary>
    public class YoyoController : MonoBehaviour
    {
        [Header("Yoyo Settings")]
        [SerializeField] private float maxTetherLength = 5f;
        [SerializeField] private float yoyoSpeed = 15f;
        [SerializeField] private float returnSpeed = 20f;
        [SerializeField] private float springStrength = 50f;
        [SerializeField] private float damping = 5f;

        [Header("Attack Settings")]
        [SerializeField] private float baseDamage = 10f;
        [SerializeField] private float maxChargeDamage = 30f;
        [SerializeField] private float chargeTime = 1.5f;
        [SerializeField] private float spikeSpeed = 25f;
        [SerializeField] private float parryWindow = 0.2f;

        [Header("Visual Settings")]
        [SerializeField] private LineRenderer stringRenderer;
        [SerializeField] private SpriteRenderer yoyoSprite;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color chargeColor = Color.yellow;
        [SerializeField] private Color parryColor = Color.cyan;

        [Header("References")]
        [SerializeField] private Transform playerTransform;

        // State
        private Vector2 yoyoPosition;
        private Vector2 yoyoVelocity;
        private Vector2 targetPosition;
        private bool isSpiking;
        private bool isCharging;
        private float chargeProgress;
        private float parryTimer;
        private bool isParrying;

        private Camera mainCamera;

        private void Awake()
        {
            mainCamera = Camera.main;
            
            if (playerTransform == null)
            {
                playerTransform = transform.parent;
            }

            if (stringRenderer == null)
            {
                stringRenderer = GetComponent<LineRenderer>();
            }

            yoyoPosition = (Vector2)transform.position;
            
            SetupStringRenderer();
        }

        private void SetupStringRenderer()
        {
            if (stringRenderer != null)
            {
                stringRenderer.positionCount = 2;
                stringRenderer.startWidth = 0.05f;
                stringRenderer.endWidth = 0.03f;
                stringRenderer.material = new Material(Shader.Find("Sprites/Default"));
                stringRenderer.startColor = Color.gray;
                stringRenderer.endColor = Color.gray;
            }
        }

        private void Update()
        {
            HandleInput();
            UpdateYoyoPosition();
            UpdateVisuals();
            CheckParryWindow();
        }

        private void HandleInput()
        {
            // Get cursor position in world space
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            targetPosition = new Vector2(mousePos.x, mousePos.y);

            // MB1 - Attack
            if (Input.GetMouseButtonDown(0))
            {
                StartSpike();
            }

            if (Input.GetMouseButton(0))
            {
                // Charging
                if (!isSpiking)
                {
                    isCharging = true;
                    chargeProgress = Mathf.Min(chargeProgress + Time.deltaTime / chargeTime, 1f);
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                if (isCharging && chargeProgress > 0.1f)
                {
                    ReleaseChargeAttack();
                }
                isCharging = false;
                chargeProgress = 0f;
            }

            // MB2 - Parry
            if (Input.GetMouseButtonDown(1))
            {
                StartParry();
            }
        }

        private void StartSpike()
        {
            isSpiking = true;
            Vector2 direction = (targetPosition - (Vector2)playerTransform.position).normalized;
            yoyoVelocity = direction * spikeSpeed;
        }

        private void ReleaseChargeAttack()
        {
            isSpiking = true;
            Vector2 direction = (targetPosition - (Vector2)playerTransform.position).normalized;
            float chargedSpeed = spikeSpeed * (1f + chargeProgress * 0.5f);
            yoyoVelocity = direction * chargedSpeed;
        }

        private void StartParry()
        {
            isParrying = true;
            parryTimer = parryWindow;
        }

        private void CheckParryWindow()
        {
            if (isParrying)
            {
                parryTimer -= Time.deltaTime;
                if (parryTimer <= 0f)
                {
                    isParrying = false;
                }
            }
        }

        private void UpdateYoyoPosition()
        {
            Vector2 playerPos = (Vector2)playerTransform.position;
            Vector2 toTarget = targetPosition - yoyoPosition;
            Vector2 toPlayer = playerPos - yoyoPosition;
            float distanceToPlayer = toPlayer.magnitude;

            if (isSpiking)
            {
                // Spike movement - continue until max tether or hit
                yoyoPosition += yoyoVelocity * Time.deltaTime;
                yoyoVelocity *= 0.98f; // Slight drag

                // Check if max tether reached
                if (distanceToPlayer >= maxTetherLength)
                {
                    isSpiking = false;
                }

                // Natural deceleration
                if (yoyoVelocity.magnitude < 1f)
                {
                    isSpiking = false;
                }
            }
            else
            {
                // Follow cursor with spring physics
                Vector2 springForce = toTarget.normalized * springStrength * Mathf.Min(toTarget.magnitude, 3f);
                Vector2 dampingForce = -yoyoVelocity * damping;
                
                yoyoVelocity += (springForce + dampingForce) * Time.deltaTime;
                yoyoPosition += yoyoVelocity * Time.deltaTime;

                // Enforce tether constraint
                if (distanceToPlayer > maxTetherLength)
                {
                    Vector2 constrainedPos = playerPos + (-toPlayer.normalized * maxTetherLength);
                    yoyoPosition = constrainedPos;
                    
                    // Reflect velocity along tether
                    Vector2 tetherNormal = -toPlayer.normalized;
                    yoyoVelocity = Vector2.Reflect(yoyoVelocity, tetherNormal) * 0.5f;
                }
            }

            transform.position = yoyoPosition;
        }

        private void UpdateVisuals()
        {
            // Update string
            if (stringRenderer != null)
            {
                stringRenderer.SetPosition(0, playerTransform.position);
                stringRenderer.SetPosition(1, transform.position);
            }

            // Update yoyo color based on state
            if (yoyoSprite != null)
            {
                if (isParrying)
                {
                    yoyoSprite.color = parryColor;
                }
                else if (isCharging)
                {
                    yoyoSprite.color = Color.Lerp(normalColor, chargeColor, chargeProgress);
                }
                else
                {
                    yoyoSprite.color = normalColor;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Check for enemy hit
            if (other.CompareTag("Enemy"))
            {
                DamageSystem enemyHealth = other.GetComponent<DamageSystem>();
                if (enemyHealth != null)
                {
                    float damage = baseDamage;
                    
                    // Apply charge bonus if was charging
                    if (chargeProgress > 0.1f)
                    {
                        damage = Mathf.Lerp(baseDamage, maxChargeDamage, chargeProgress);
                    }

                    // Spike bonus - more damage when moving fast
                    if (isSpiking && yoyoVelocity.magnitude > spikeSpeed * 0.5f)
                    {
                        damage *= 1.5f;
                    }

                    enemyHealth.TakeDamage(damage);
                    CreateHitEffect(other.transform.position);
                }
            }

            // Check for parry
            if (isParrying && other.CompareTag("EnemyProjectile"))
            {
                // Deflect the projectile
                Rigidbody2D projectileRb = other.GetComponent<Rigidbody2D>();
                if (projectileRb != null)
                {
                    Vector2 deflectDir = (other.transform.position - playerTransform.position).normalized;
                    projectileRb.linearVelocity = deflectDir * projectileRb.linearVelocity.magnitude * 1.5f;
                    other.gameObject.tag = "DeflectedProjectile";
                }
                
                CreateParryEffect(other.transform.position);
            }
        }

        private void CreateHitEffect(Vector3 position)
        {
            // Simple hit effect - spawn particles or flash
            // For MVP, we'll just log it
            Debug.Log($"Hit at {position}! Damage dealt.");
        }

        private void CreateParryEffect(Vector3 position)
        {
            Debug.Log($"Parry successful at {position}!");
        }

        /// <summary>
        /// Gets the current charge progress (0-1).
        /// </summary>
        public float GetChargeProgress()
        {
            return chargeProgress;
        }

        /// <summary>
        /// Returns true if currently in parry window.
        /// </summary>
        public bool IsParrying()
        {
            return isParrying;
        }
    }
}
