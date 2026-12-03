using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private PlayerHealthManager health;
    [SerializeField] private PlayerShooting shooting;

    [Header("Health")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Color fullColor = new Color(0.18f, 0.77f, 0.71f);
    [SerializeField] private Color lowColor = new Color(0.90f, 0.28f, 0.30f);
    [SerializeField] private float barSpeed = 6f;

    [Header("Ammo")]
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private Color ammoColor = Color.white;
    [SerializeField] private Color emptyAmmoColor = new Color(0.90f, 0.28f, 0.30f);

    private int lastAmmo = -1;

    private void Update()
    {
        UpdateHealth();
        UpdateAmmo();
    }

    private void UpdateHealth()
    {
        if (health == null || healthFill == null) return;

        float target = health.HealthPercent;
        healthFill.fillAmount = Mathf.Lerp(healthFill.fillAmount, target, barSpeed * Time.unscaledDeltaTime);
        healthFill.color = Color.Lerp(lowColor, fullColor, healthFill.fillAmount);
    }

    private void UpdateAmmo()
    {
        if (shooting == null || ammoText == null) return;

        if (shooting.InfiniteAmmo)
        {
            if (lastAmmo != -2) { ammoText.text = "∞"; ammoText.color = ammoColor; lastAmmo = -2; }
            return;
        }

        int ammo = shooting.CurrentAmmo;
        if (ammo == lastAmmo) return; // solo actualiza el texto si cambia
        lastAmmo = ammo;

        ammoText.text = $"{ammo} / {shooting.MaxAmmo}";
        ammoText.color = ammo > 0 ? ammoColor : emptyAmmoColor;
    }
}