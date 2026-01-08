using UnityEngine;

namespace YoyoPVP.Player
{
    /// <summary>
    /// Handles player movement and basic input.
    /// Uses WASD for movement with Rigidbody2D physics.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float acceleration = 10f;
        [SerializeField] private float deceleration = 10f;

        [Header("References")]
        [SerializeField] private YoyoController yoyoController;

        private Rigidbody2D rb;
        private Vector2 moveInput;
        private Vector2 currentVelocity;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f; // Top-down view, no gravity
            rb.freezeRotation = true;

            if (yoyoController == null)
            {
                yoyoController = GetComponentInChildren<YoyoController>();
            }
        }

        private void Update()
        {
            // Get movement input
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
            moveInput = moveInput.normalized;
        }

        private void FixedUpdate()
        {
            ApplyMovement();
        }

        private void ApplyMovement()
        {
            Vector2 targetVelocity = moveInput * moveSpeed;
            
            // Smooth acceleration/deceleration
            if (moveInput.magnitude > 0.1f)
            {
                currentVelocity = Vector2.Lerp(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
            }
            else
            {
                currentVelocity = Vector2.Lerp(currentVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
            }

            rb.linearVelocity = currentVelocity;
        }

        /// <summary>
        /// Gets the current movement direction for yoyo calculations.
        /// </summary>
        public Vector2 GetMoveDirection()
        {
            return moveInput;
        }

        /// <summary>
        /// Gets the current velocity for momentum-based mechanics.
        /// </summary>
        public Vector2 GetVelocity()
        {
            return currentVelocity;
        }
    }
}
