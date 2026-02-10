using UnityEngine;
using TMPro;

public class EconomyManager : MonoBehaviour
{
    [Header("Economy Settings")]
    public int startingGold = 50;

    [Tooltip("How much gold added every tick.")]
    public int incomePerTick = 5;

    [Tooltip("Seconds per income tick.")]
    public float incomeTickSeconds = 1f;

    [Header("UI")]
    public TMP_Text economyText;

    public int Gold { get; private set; }

    private float _timer;

    private void Start()
    {
        Gold = startingGold;
        UpdateUI();
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if (_timer >= incomeTickSeconds)
        {
            _timer -= incomeTickSeconds;
            AddGold(incomePerTick);
        }
    }

    public void AddGold(int amount)
    {
        Gold += amount;
        UpdateUI();
    }

    public bool TrySpend(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        UpdateUI();
        return true;
    }

    private void UpdateUI()
    {
        if (economyText != null)
            economyText.text = $"Economy: {Gold}";
    }
}
