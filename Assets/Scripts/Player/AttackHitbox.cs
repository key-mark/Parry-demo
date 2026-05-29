using UnityEngine;

namespace ParryDemo
{
    /// <summary>
    /// Attached to the attack hitbox child GameObject.
    /// Forwards trigger collisions to the parent PlayerController for damage,
    /// and calls OnHitByPlayer on EnemyAI for stun feedback.
    /// </summary>
    public class AttackHitbox : MonoBehaviour
    {
        private PlayerController _owner;

        public void Initialize(PlayerController owner)
        {
            _owner = owner;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_owner == null) return;

            // Deal damage via HealthComponent
            HealthComponent targetHealth = other.GetComponent<HealthComponent>();
            if (targetHealth != null)
            {
                float damage = _owner.attackDamage;

                if (_owner.HasParryReady)
                {
                    damage *= _owner.counterAttackDamageMultiplier;
                    _owner.ConsumeParryReady();
                    Debug.Log($"[Player] Counter-attack! Dealing {damage} damage to {other.name}.");
                }

                targetHealth.TakeDamage(damage);
                Debug.Log($"[Player] Hit {other.name} for {damage} damage.");
            }

            // Notify EnemyAI for stun effect
            EnemyAI enemyAI = other.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.OnHitByPlayer();
            }
        }
    }
}
