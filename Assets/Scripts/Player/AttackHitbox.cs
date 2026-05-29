using UnityEngine;

namespace ParryDemo
{
    /// <summary>
    /// Attached to the attack hitbox child GameObject.
    /// Uses OnTriggerStay2D with a one-shot flag so hits register even if
    /// the hitbox is already overlapping the target when activated.
    /// </summary>
    public class AttackHitbox : MonoBehaviour
    {
        private PlayerController _owner;
        private bool _hasHitThisAttack;

        public void Initialize(PlayerController owner)
        {
            _owner = owner;
        }

        private void OnEnable()
        {
            _hasHitThisAttack = false;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_owner == null) return;
            if (_hasHitThisAttack) return;

            // Skip self-hit: don't damage the player's own collider
            if (other.gameObject == _owner.gameObject) return;

            HealthComponent targetHealth = other.GetComponent<HealthComponent>();
            if (targetHealth != null)
            {
                _hasHitThisAttack = true;

                float damage = _owner.attackDamage;

                if (_owner.HasParryReady)
                {
                    damage *= _owner.counterAttackDamageMultiplier;
                    _owner.ConsumeParryReady();
                    Debug.Log($"[Player] COUNTER-ATTACK! Dealing {damage} damage to {other.name}.");
                }
                else
                {
                    Debug.Log($"[Player] Hit {other.name} for {damage} damage.");
                }

                targetHealth.TakeDamage(damage);
            }

            EnemyAI enemyAI = other.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.OnHitByPlayer();
            }
        }
    }
}
