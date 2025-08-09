using UnityEngine;

namespace Platformer
{
    public abstract class State : MonoBehaviour
    {
        public abstract State RunCurrentState();
    }
}
