using UnityEngine;

namespace Platformer
{
    public class AIAttackState : State
    {
        public ChaseState chaseState; 
        public Transform player;
        public float attackRange = 1.5f;
        public float attackCooldown = 1f;
        public int attackDamage = 10;

        private float nextAttackTime = 0f;
        private Health playerHealth;

        private void Start()
        {
            if (player != null)
            {
                playerHealth = player.GetComponent<Health>();
            }
        }

        public override State RunCurrentState()
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance > attackRange)
            {
                return chaseState;
            }

            if (Time.time >= nextAttackTime)
            {
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                    Debug.Log($"Attacked player for {attackDamage} damage!");
                }
                else
                {
                    Debug.LogWarning("No Health component found on player!");
                }

                nextAttackTime = Time.time + attackCooldown;
            }

            return this;
        }
    }
}