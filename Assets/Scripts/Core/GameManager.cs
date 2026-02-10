using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Match Settings")]
    public float levelDurationSeconds = 90f;

    [Header("References")]
    public BaseController userBase;
    public BaseController enemyBase;

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text gameOverText;

    private float _timeLeft;
    private bool _ended;

    public bool IsEnded => _ended;

    private void Start()
    {
        _timeLeft = levelDurationSeconds;

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        UpdateTimerUI();
    }

    private void Update()
    {
        if (_ended) return;

        // Time countdown
        _timeLeft -= Time.deltaTime;
        if (_timeLeft < 0) _timeLeft = 0;
        UpdateTimerUI();

        // End by time
        if (_timeLeft <= 0f)
        {
            // Decide winner by remaining base HP (or declare draw)
            if (userBase.currentHealth > enemyBase.currentHealth) EndGame("TIME UP - YOU WIN");
            else if (enemyBase.currentHealth > userBase.currentHealth) EndGame("TIME UP - YOU LOSE");
            else EndGame("TIME UP - DRAW");
            return;
        }

        // End by base destruction
        if (userBase.IsDead) EndGame("YOUR BASE DESTROYED - YOU LOSE");
        else if (enemyBase.IsDead) EndGame("ENEMY BASE DESTROYED - YOU WIN");
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;

        int seconds = Mathf.CeilToInt(_timeLeft);
        int m = seconds / 60;
        int s = seconds % 60;
        timerText.text = $"{m:00}:{s:00}";
    }

    public void EndGame(string message)
    {
        _ended = true;

        if (gameOverText != null)
        {
            gameOverText.text = message;
            gameOverText.gameObject.SetActive(true);
        }

        // Optional: pause
        // Time.timeScale = 0f;
    }
}
