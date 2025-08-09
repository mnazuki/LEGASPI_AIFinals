using UnityEngine;
using UnityEngine.AI; // Needed for NavMeshAgent

namespace Platformer
{
    public class ChaseState : State
    {
        public AIAttackState AttackState;
        public IdleState IdleState;
        public bool isInAttackRange;
        public Transform player;
        private NavMeshAgent agent;
        public float attackRange = 1.5f;

        private void Awake()
        {
            agent = GetComponentInParent<NavMeshAgent>();
        }

        public override State RunCurrentState()
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance <= attackRange)
            {
                isInAttackRange = true;
                return AttackState; 
            }
            else if (distance > IdleState.detectionRange)
            {
                isInAttackRange = false;
                return IdleState;
            }
            else
            {
                agent.SetDestination(player.position);
                return this;
            }
        }
    }
}
