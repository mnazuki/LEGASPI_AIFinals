using UnityEngine;
using TMPro;

namespace Platformer
{
    public class HealthTextUpdater : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI healthText;

        public void UpdateHealthText(float healthPercentage)
        {
            int healthValue = Mathf.RoundToInt(healthPercentage * 100);
            healthText.text = $"Health: {healthValue}%";
        }
    }
}
