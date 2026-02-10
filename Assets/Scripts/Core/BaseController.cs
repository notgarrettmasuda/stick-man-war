using UnityEngine;
using TMPro;

public class BaseController : MonoBehaviour
{
    public float maxHealth = 200f;
    public float currentHealth;

    [Header("Optional UI")]
    public TMP_Text baseHealthText;

    private void Awake()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (baseHealthText != null)
            baseHealthText.text = $"Base HP: {Mathf.CeilToInt(currentHealth)}";
    }

    public bool IsDead => currentHealth <= 0;
}
