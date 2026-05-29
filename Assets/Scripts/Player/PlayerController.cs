using UnityEngine;

namespace ParryDemo
{
    /// <summary>
    /// Core player controller for a 2D parry-combat system.
    /// Handles movement, attack, parry, dodge, and health integration.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        #region State

        public enum PlayerState
        {
            Idle,
            Attacking,
            Parrying,
            Dodging,
            Dead
        }

        #endregion

        #region Inspector Fields

        [Header("Movement")]
        public float moveSpeed = 5f;

        [Header("Attack")]
        public float attackDamage = 10f;
        public float attackCooldown = 0.5f;
        public float attackRange = 1f;
        public GameObject attackHitbox;
        [Tooltip("Reference to the AttackHitbox script on the attackHitbox child. Auto-resolved.")]
        public AttackHitbox attackHitboxScript;

        [Header("Parry")]
        public float parryWindowDuration = 0.2f;
        public float parryCooldown = 0.5f;

        [Header("Dodge")]
        public float dodgeDistance = 3f;
        public float dodgeDuration = 0.2f;
        public float dodgeCooldown = 0.5f;
        [Tooltip("Extra invincibility time after the dash movement ends.")]
        public float dodgeInvincibleDuration = 0.1f;

        [Header("Counter Attack")]
        [Tooltip("Damage multiplier applied when attacking after a successful parry.")]
        public float counterAttackDamageMultiplier = 2f;

        [Header("References")]
        public HealthComponent healthComponent;

        #endregion

        #region Private State

        private PlayerState _state = PlayerState.Idle;
        private bool _facingRight = true;
        private float _attackCooldownTimer;
        private float _parryCooldownTimer;
        private float _dodgeCooldownTimer;
        private bool _hasParryReady;
        private Vector2 _moveInput;
        private Rigidbody2D _rb;
        private SpriteRenderer _spriteRenderer;

        #endregion

        #region Public Properties

        /// <summary>
        /// True while the player is in the parrying window.
        /// EnemyAI checks this before dealing damage; if true, it calls NotifyParrySuccess() instead.
        /// </summary>
        public bool IsParrying => _state == PlayerState.Parrying;

        /// <summary>
        /// True while the player is dodging (includes post-dash invincibility grace period).
        /// EnemyAI should skip damage when this is true.
        /// </summary>
        public bool IsInvincible => _state == PlayerState.Dodging;

        /// <summary>
        /// True after a successful parry, until the next attack consumes it as a counter-attack.
        /// </summary>
        public bool HasParryReady => _hasParryReady;

        /// <summary>
        /// Exposes the current state for external inspection.
        /// </summary>
        public PlayerState CurrentState => _state;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            if (healthComponent == null)
                healthComponent = GetComponent<HealthComponent>();

            // Attack hitbox starts disabled
            if (attackHitbox != null)
            {
                attackHitbox.SetActive(false);
                attackHitboxScript = attackHitbox.GetComponent<AttackHitbox>();
                if (attackHitboxScript != null)
                    attackHitboxScript.Initialize(this);
            }

            gameObject.layer = LayerMask.NameToLayer("Player");
        }

        private void Start()
        {
            healthComponent?.OnDeath?.AddListener(HandleDeath);
        }

        private void OnDestroy()
        {
            healthComponent?.OnDeath?.RemoveListener(HandleDeath);
        }

        private void Update()
        {
            if (_state == PlayerState.Dead) return;

            TickCooldowns();

            // Only process new action inputs while Idle
            if (_state == PlayerState.Idle)
            {
                ProcessMovementInput();
                ProcessActionInput();
            }
        }

        private void FixedUpdate()
        {
            if (_state == PlayerState.Idle)
            {
                ApplyMovement();
            }
        }

        #endregion

        #region Input Processing

        private void ProcessMovementInput()
        {
            _moveInput.x = Input.GetAxisRaw("Horizontal");

            if (_moveInput.x != 0f)
            {
                FlipSprite(_moveInput.x > 0f);
            }
        }

        private void ProcessActionInput()
        {
            // Attack (J key)
            if (Input.GetKeyDown(KeyCode.J) && _attackCooldownTimer <= 0f)
            {
                StartAttack();
                return;
            }

            // Parry (K key)
            if (Input.GetKeyDown(KeyCode.K) && _parryCooldownTimer <= 0f)
            {
                StartParry();
                return;
            }

            // Dodge (Space)
            if (Input.GetKeyDown(KeyCode.Space) && _dodgeCooldownTimer <= 0f)
            {
                StartDodge();
                return;
            }
        }

        private void TickCooldowns()
        {
            if (_attackCooldownTimer > 0f) _attackCooldownTimer -= Time.deltaTime;
            if (_parryCooldownTimer > 0f) _parryCooldownTimer -= Time.deltaTime;
            if (_dodgeCooldownTimer > 0f) _dodgeCooldownTimer -= Time.deltaTime;
        }

        #endregion

        #region Movement

        private void ApplyMovement()
        {
            Vector2 velocity = _rb.velocity;
            velocity.x = _moveInput.x * moveSpeed;
            _rb.velocity = velocity;
        }

        private void FlipSprite(bool faceRight)
        {
            if (_facingRight == faceRight) return;
            _facingRight = faceRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }

        #endregion

        #region Attack

        private void StartAttack()
        {
            _state = PlayerState.Attacking;
            _attackCooldownTimer = attackCooldown;
            _moveInput = Vector2.zero;
            _rb.velocity = new Vector2(0f, _rb.velocity.y);

            if (attackHitbox != null)
                attackHitbox.SetActive(true);

            StartCoroutine(AttackRoutine());
        }

        private System.Collections.IEnumerator AttackRoutine()
        {
            // Brief window where the hitbox is active
            yield return new WaitForSeconds(0.1f);

            if (attackHitbox != null)
                attackHitbox.SetActive(false);

            _state = PlayerState.Idle;
        }

        #endregion

        #region Parry

        private void StartParry()
        {
            _state = PlayerState.Parrying;
            _parryCooldownTimer = parryCooldown;
            _moveInput = Vector2.zero;
            _rb.velocity = new Vector2(0f, _rb.velocity.y);

            Debug.Log("[Player] Parry started — parry window open.");
            StartCoroutine(ParryRoutine());
        }

        private System.Collections.IEnumerator ParryRoutine()
        {
            yield return new WaitForSeconds(parryWindowDuration);

            // Window closed without a successful parry
            _state = PlayerState.Idle;
        }

        /// <summary>
        /// Called by EnemyAI (or other external source) when an attack is intercepted
        /// during the parry window. Triggers parry success visual + logic.
        /// </summary>
        public void NotifyParrySuccess()
        {
            if (_state != PlayerState.Parrying) return;

            Debug.Log("[Player] Parry SUCCESS!");

            // Visual feedback on player
            if (healthComponent != null)
            {
                healthComponent.FlashColor(new Color(1f, 0.84f, 0f)); // Gold
            }

            // Global combat effects: slow motion + shockwave + gold flash
            CombatEffects.PlayParrySuccess(transform);

            // Enable counter-attack on next strike
            _hasParryReady = true;

            // End parry state early — the parry already resolved
            StopAllCoroutines();
            _state = PlayerState.Idle;

            if (attackHitbox != null)
                attackHitbox.SetActive(false);
        }

        /// <summary>
        /// Consumes the parry-ready flag (called by AttackHitbox after using the counter-attack).
        /// </summary>
        public void ConsumeParryReady()
        {
            _hasParryReady = false;
        }

        #endregion

        #region Dodge

        private void StartDodge()
        {
            _state = PlayerState.Dodging;
            _dodgeCooldownTimer = dodgeCooldown;

            // Capture current movement direction before zeroing input
            Vector2 dodgeDir = _moveInput;
            if (dodgeDir.sqrMagnitude < 0.01f)
            {
                // Default to facing direction when no input
                dodgeDir = _facingRight ? Vector2.right : Vector2.left;
            }
            else
            {
                dodgeDir.Normalize();
            }

            _moveInput = Vector2.zero;
            _rb.velocity = Vector2.zero;

            Debug.Log($"[Player] Dodge started — direction: {dodgeDir}");
            StartCoroutine(DodgeRoutine(dodgeDir));
        }

        private System.Collections.IEnumerator DodgeRoutine(Vector2 direction)
        {
            float dashSpeed = dodgeDistance / dodgeDuration;
            float elapsed = 0f;

            // Phase 1 — Dash movement
            while (elapsed < dodgeDuration)
            {
                _rb.velocity = direction * dashSpeed;
                elapsed += Time.deltaTime;
                yield return null;
            }

            _rb.velocity = Vector2.zero;

            // Phase 2 — Remaining invincibility grace period (state stays Dodging)
            yield return new WaitForSeconds(dodgeInvincibleDuration);

            _state = PlayerState.Idle;
            Debug.Log("[Player] Dodge ended.");
        }

        #endregion

        #region Death

        private void HandleDeath()
        {
            _state = PlayerState.Dead;
            _moveInput = Vector2.zero;

            if (_rb != null)
                _rb.velocity = Vector2.zero;

            if (attackHitbox != null)
                attackHitbox.SetActive(false);

            StopAllCoroutines();
            Debug.Log("[Player] Player died.");
        }

        #endregion

        #region Editor Visualization

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Vector3 dir = _facingRight ? Vector3.right : Vector3.left;
            Gizmos.DrawLine(transform.position, transform.position + dir * attackRange);
        }

        #endregion
    }
}
