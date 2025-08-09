using UnityEngine;

namespace Platformer
{
    public class IdleState : State
    {
        public ChaseState chaseState;
        public bool canSeeThePlayer;
        public Transform player;     // Assign player here in Inspector
        public float detectionRange = 5f;

        public override State RunCurrentState()
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (distance <= detectionRange)
            {
                canSeeThePlayer = true;
                return chaseState;
            }
            else
            {
                canSeeThePlayer = false;
                return this;
            }
        }
    }
}
