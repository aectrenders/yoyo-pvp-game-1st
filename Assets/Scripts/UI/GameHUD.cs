using UnityEngine;
using UnityEngine.UI;
using YoyoPVP.Combat;

namespace YoyoPVP.UI
{
    /// <summary>
    /// Simple HUD displaying player health, wave info, and charge indicator.
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [Header("Health UI")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Text healthText;

        [Header("Charge UI")]
        [SerializeField] private Slider chargeSlider;
        [SerializeField] private Image chargeSliderFill;
        [SerializeField] private Color chargeStartColor = Color.yellow;
        [SerializeField] private Color chargeEndColor = Color.red;

        [Header("Wave UI")]
        [SerializeField] private Text waveText;
        [SerializeField] private Text enemiesText;
        [SerializeField] private Text killsText;

        [Header("References")]
        [SerializeField] private DamageSystem playerHealth;

        private YoyoPVP.Player.YoyoController yoyoController;

        private void Start()
        {
            // Find player components
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<DamageSystem>();
                yoyoController = player.GetComponentInChildren<YoyoPVP.Player.YoyoController>();

                if (playerHealth != null)
                {
                    playerHealth.OnHealthChanged += UpdateHealthUI;
                    UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.MaxHealth);
                }
            }
        }

        private void Update()
        {
            UpdateChargeUI();
            UpdateWaveUI();
        }

        private void UpdateHealthUI(float current, float max)
        {
            if (healthSlider != null)
            {
                healthSlider.maxValue = max;
                healthSlider.value = current;
            }

            if (healthText != null)
            {
                healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
            }
        }

        private void UpdateChargeUI()
        {
            if (yoyoController == null || chargeSlider == null) return;

            float charge = yoyoController.GetChargeProgress();
            chargeSlider.value = charge;

            if (chargeSliderFill != null)
            {
                chargeSliderFill.color = Color.Lerp(chargeStartColor, chargeEndColor, charge);
            }
        }

        private void UpdateWaveUI()
        {
            var gm = YoyoPVP.Core.GameManager.Instance;
            if (gm == null) return;

            if (waveText != null)
            {
                waveText.text = $"Wave: {gm.CurrentWave}";
            }

            if (enemiesText != null)
            {
                enemiesText.text = $"Enemies: {gm.EnemiesRemaining}";
            }

            if (killsText != null)
            {
                killsText.text = $"Kills: {gm.TotalKills}";
            }
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged -= UpdateHealthUI;
            }
        }
    }
}
