using UnityEngine;

namespace ParryDemo
{
    /// <summary>
    /// Enemy AI with patrol, chase, and attack behaviours for a 2D parry-combat game.
    /// Uses an FSM: Patrol → Chase → AttackWindup → Attacking → Hurt/Dead.
    /// </summary>
    public class EnemyAI : MonoBehaviour
    {
        public enum EnemyState
        {
            Patrol,
            Chase,
            AttackWindup,
            Attacking,
            Hurt,
            Dead
        }

        [Header("Movement")]
        [Tooltip("Movement speed while patrolling between waypoints.")]
        public float patrolSpeed = 2f;

        [Tooltip("Movement speed while chasing the player.")]
        public float chaseSpeed = 4f;

        [Tooltip("Left patrol waypoint position.")]
        public Transform patrolWaypointLeft;

        [Tooltip("Right patrol waypoint position.")]
        public Transform patrolWaypointRight;

        [Header("Detection")]
        [Tooltip("Distance at which the enemy detects and begins chasing the player.")]
        public float detectionRange = 8f;

        [Tooltip("Distance at which the enemy begins its attack windup.")]
        public float attackRange = 2f;

        [Header("Attack")]
        [Tooltip("Duration of the warning windup before the attack lands.")]
        public float windupDuration = 0.8f;

        [Tooltip("Max scale multiplier reached at the end of the windup (scale grows to signal timing).")]
        public float windupMaxScale = 1.3f;

        [Tooltip("Duration of the hit flash when attack lands.")]
        public float hitFlashDuration = 0.08f;

        [Tooltip("Cooldown period after an attack before the enemy can attack again.")]
        public float attackCooldown = 1.5f;

        [Tooltip("Damage dealt to the player on a successful hit.")]
        public float attackDamage = 20f;

        [Header("Stun")]
        [Tooltip("Duration of stun when hit by a normal player attack.")]
        public float normalHitStunDuration = 0.3f;

        [Tooltip("Duration of stun when the enemy is parried by the player.")]
        public float parriedStunDuration = 2.5f;

        [Header("Colors")]
        [Tooltip("Sprite color during the attack windup warning phase.")]
        public Color warningColor = Color.red;

        [Tooltip("Sprite color when stunned by a normal player hit.")]
        public Color hurtColor = Color.white;

        [Tooltip("Sprite color when parried by the player.")]
        public Color parriedColor = Color.yellow;

        [Header("References")]
        [Tooltip("Reference to the PlayerController. Automatically found if left null.")]
        public PlayerController playerController;

        [Tooltip("Reference to the player's HealthComponent. Grabbed from playerController if left null.")]
        public HealthComponent playerHealth;

        [Tooltip("Reference to this enemy's HealthComponent. Grabbed automatically from self.")]
        public HealthComponent healthComponent;

        // --- State machine ---
        private EnemyState _currentState = EnemyState.Patrol;
        private float _stateTimer;
        private float _attackCooldownTimer;

        // --- Patrol ---
        private Vector3 _currentWaypointTarget;

        // --- Visual ---
        private SpriteRenderer _spriteRenderer;
        private Color _originalColor;
        private Vector3 _originalScale;

        // --- Facing ---
        private bool _facingRight = true;

        // ------------------------------------------------------------------

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer != null)
                _originalColor = _spriteRenderer.color;

            _originalScale = transform.localScale;

            // Grab own health component
            if (healthComponent == null)
                healthComponent = GetComponent<HealthComponent>();

            // Auto-find player controller if not assigned
            if (playerController == null)
                playerController = FindObjectOfType<PlayerController>();

            // Grab player health from player controller
            if (playerController != null && playerHealth == null)
                playerHealth = playerController.GetComponent<HealthComponent>();

            // Set layer to Enemy
            gameObject.layer = LayerMask.NameToLayer("Enemy");

            // Initial patrol target
            if (patrolWaypointLeft != null)
                _currentWaypointTarget = patrolWaypointLeft.position;
            else if (patrolWaypointRight != null)
                _currentWaypointTarget = patrolWaypointRight.position;
            else
                _currentWaypointTarget = transform.position;
        }

        private void Start()
        {
            healthComponent?.OnDeath?.AddListener(OnDeathHandler);
        }

        private void Update()
        {
            if (_currentState == EnemyState.Dead)
                return;

            TickTimers();
            CheckPlayerDeath();

            switch (_currentState)
            {
                case EnemyState.Patrol:       UpdatePatrol();       break;
                case EnemyState.Chase:        UpdateChase();        break;
                case EnemyState.AttackWindup: UpdateAttackWindup(); break;
                case EnemyState.Attacking:    UpdateAttacking();    break;
                case EnemyState.Hurt:         UpdateHurt();         break;
            }
        }

        // ------------------------------------------------------------------
        // Timer helpers
        // ------------------------------------------------------------------

        private void TickTimers()
        {
            if (_stateTimer > 0f)
                _stateTimer -= Time.deltaTime;

            if (_attackCooldownTimer > 0f)
                _attackCooldownTimer -= Time.deltaTime;
        }

        private void CheckPlayerDeath()
        {
            if (playerHealth != null && playerHealth.IsDead)
            {
                if (_currentState is EnemyState.Chase or EnemyState.AttackWindup or EnemyState.Attacking)
                {
                    RestoreAppearance();
                    _currentState = EnemyState.Patrol;
                }
            }
        }

        // ------------------------------------------------------------------
        // Patrol
        // ------------------------------------------------------------------

        private void UpdatePatrol()
        {
            // Move toward current waypoint
            Vector3 dir = (_currentWaypointTarget - transform.position).normalized;
            transform.position += dir * patrolSpeed * Time.deltaTime;

            // Face movement direction
            if (Mathf.Abs(dir.x) > 0.01f)
                FaceDirection(dir.x > 0f);

            // Check if waypoint reached
            if (Vector3.Distance(transform.position, _currentWaypointTarget) < 0.1f)
                SwapWaypointTarget();

            // Detect player
            if (PlayerInDetectionRange())
                TransitionTo(EnemyState.Chase);
        }

        private void SwapWaypointTarget()
        {
            if (patrolWaypointLeft == null || patrolWaypointRight == null)
                return; // can't swap if either is missing

            if (_currentWaypointTarget == patrolWaypointLeft.position)
                _currentWaypointTarget = patrolWaypointRight.position;
            else
                _currentWaypointTarget = patrolWaypointLeft.position;
        }

        // ------------------------------------------------------------------
        // Chase
        // ------------------------------------------------------------------

        private void UpdateChase()
        {
            if (playerController == null)
            {
                TransitionTo(EnemyState.Patrol);
                return;
            }

            Vector3 playerPos = playerController.transform.position;
            Vector3 dir = (playerPos - transform.position).normalized;
            transform.position += dir * chaseSpeed * Time.deltaTime;

            // Face player
            if (Mathf.Abs(dir.x) > 0.01f)
                FaceDirection(dir.x > 0f);

            // Check distance
            float distToPlayer = Vector3.Distance(transform.position, playerPos);

            // Enter attack windup if in range and cooldown elapsed
            if (distToPlayer <= attackRange && _attackCooldownTimer <= 0f)
            {
                _currentState = EnemyState.AttackWindup;
                _stateTimer = windupDuration;
                if (_spriteRenderer != null)
                    _spriteRenderer.color = warningColor;
                return;
            }

            // Lost the player
            if (distToPlayer > detectionRange)
                TransitionTo(EnemyState.Patrol);
        }

        // ------------------------------------------------------------------
        // Attack Windup
        // ------------------------------------------------------------------

        private void UpdateAttackWindup()
        {
            if (playerController == null)
            {
                TransitionTo(EnemyState.Patrol);
                return;
            }

            float distToPlayer = Vector3.Distance(transform.position, playerController.transform.position);

            // Player left range → cancel windup
            if (distToPlayer > attackRange)
            {
                RestoreAppearance();
                TransitionTo(EnemyState.Chase);
                return;
            }

            // Progressive scale + color during windup
            float progress = 1f - (_stateTimer / windupDuration); // 0→1
            if (_spriteRenderer != null)
                _spriteRenderer.color = Color.Lerp(_originalColor, warningColor, progress);
            transform.localScale = Vector3.Lerp(_originalScale, _originalScale * windupMaxScale, progress);

            // Windup finished → perform attack
            if (_stateTimer <= 0f)
            {
                _currentState = EnemyState.Attacking;
                _stateTimer = attackCooldown;
                PerformAttack();
            }
        }

        // ------------------------------------------------------------------
        // Attacking (cooldown / recovery)
        // ------------------------------------------------------------------

        private void UpdateAttacking()
        {
            if (_stateTimer <= 0f)
            {
                RestoreAppearance();

                if (playerController != null && PlayerInDetectionRange())
                    TransitionTo(EnemyState.Chase);
                else
                    TransitionTo(EnemyState.Patrol);
            }
        }

        // ------------------------------------------------------------------
        // Hurt (stun from normal hit or parry)
        // ------------------------------------------------------------------

        private void UpdateHurt()
        {
            if (_stateTimer <= 0f)
            {
                RestoreAppearance();

                if (playerController != null && PlayerInDetectionRange())
                    TransitionTo(EnemyState.Chase);
                else
                    TransitionTo(EnemyState.Patrol);
            }
        }

        // ------------------------------------------------------------------
        // Combat
        // ------------------------------------------------------------------

        /// <summary>
        /// Called at the end of the windup. Checks the player's state and either
        /// deals damage or triggers a parry/miss.
        /// </summary>
        private void PerformAttack()
        {
            if (playerController == null || playerHealth == null)
                return;

            // Re-check range (player may have moved during windup)
            float distToPlayer = Vector3.Distance(transform.position, playerController.transform.position);
            if (distToPlayer > attackRange)
                return;

            // Hit flash: scale bounce + white blink
            StartCoroutine(HitFlashRoutine());

            // Player is parrying → enemy is staggered
            if (playerController.IsParrying)
            {
                playerController.NotifyParrySuccess();
                EnterStun(parriedStunDuration, parriedColor);
                return;
            }

            // Player is invincible → miss, no damage
            if (playerController.IsInvincible)
                return;

            // Normal hit
            playerHealth.TakeDamage(attackDamage);
            CombatEffects.PlayHitReact();
        }

        private System.Collections.IEnumerator HitFlashRoutine()
        {
            // Strike pose: quickly shrink
            transform.localScale = _originalScale * 0.8f;

            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = Color.white;
            }

            yield return new WaitForSeconds(hitFlashDuration);

            // Recover
            transform.localScale = _originalScale;
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = _originalColor;
            }
        }

        /// <summary>
        /// Called by the player's attack script when this enemy is hit.
        /// Triggers a short stun and white flash.
        /// </summary>
        public void OnHitByPlayer()
        {
            if (_currentState == EnemyState.Dead)
                return;

            // If the enemy was winding up, cancel it
            if (_currentState == EnemyState.AttackWindup)
                RestoreAppearance();

            EnterStun(normalHitStunDuration, hurtColor);
        }

        /// <summary>
        /// Puts the enemy into the Hurt (stun) state with the given duration and colour.
        /// </summary>
        private void EnterStun(float duration, Color stunColor)
        {
            // Cancel any running coroutines (like HitFlashRoutine) to prevent color override
            StopAllCoroutines();

            _currentState = EnemyState.Hurt;
            _stateTimer = duration;

            transform.localScale = _originalScale;
            if (_spriteRenderer != null)
                _spriteRenderer.color = stunColor;
        }

        // ------------------------------------------------------------------
        // Death
        // ------------------------------------------------------------------

        private void OnDeathHandler()
        {
            _currentState = EnemyState.Dead;
            gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        private bool PlayerInDetectionRange()
        {
            if (playerController == null) return false;
            return Vector3.Distance(transform.position, playerController.transform.position) <= detectionRange;
        }

        private void FaceDirection(bool faceRight)
        {
            if (_facingRight == faceRight) return;
            _facingRight = faceRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }

        private void TransitionTo(EnemyState newState)
        {
            // Clean up any state-entry-visuals before switching
            if (_currentState is EnemyState.AttackWindup or EnemyState.Attacking or EnemyState.Hurt)
                RestoreAppearance();

            _currentState = newState;
        }

        private void RestoreColor()
        {
            if (_spriteRenderer != null)
                _spriteRenderer.color = _originalColor;
        }

        private void RestoreAppearance()
        {
            RestoreColor();
            transform.localScale = _originalScale;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            // Detection range
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);

            // Attack range
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            // Waypoint links
            if (patrolWaypointLeft != null && patrolWaypointRight != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(patrolWaypointLeft.position, patrolWaypointRight.position);
                Gizmos.DrawSphere(patrolWaypointLeft.position, 0.15f);
                Gizmos.DrawSphere(patrolWaypointRight.position, 0.15f);
            }
        }
#endif
    }
}
