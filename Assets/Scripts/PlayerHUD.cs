using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] Image healthBar;
    [SerializeField] TMP_Text currentAmmoText;
    [SerializeField] TMP_Text maxAmmoText;

    FPSController player;

    private void OnEnable()
    {
        Gun.OnAmmoChanged += UpdateAmmo;
        PlayerHealth.OnPlayerDamaged += UpdateHealth;
    }

    private void OnDisable()
    {
        Gun.OnAmmoChanged -= UpdateAmmo;
        PlayerHealth.OnPlayerDamaged -= UpdateHealth;
    }

    void Start()
    {
        player = FindObjectOfType<FPSController>();
    }

    void UpdateAmmo(int ammo)
    {
        currentAmmoText.text = ammo.ToString();
    }

    void UpdateHealth(int currentHealth)
    {
        // assuming max health is 100 (adjust if needed)
        float percent = currentHealth / 100f;
        healthBar.fillAmount = percent;

        // optional: quick red flash effect
        StopAllCoroutines();
        StartCoroutine(DamageFlash());
    }

    IEnumerator DamageFlash()
    {
        healthBar.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        healthBar.color = Color.white;
    }
}
