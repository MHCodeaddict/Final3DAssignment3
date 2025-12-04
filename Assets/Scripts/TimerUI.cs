using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public GameStatsManager statsManager;

    void Update()
    {
        if (statsManager == null) return;

        float remaining = statsManager.maxTime - statsManager.SessionTime;
        int minutes = Mathf.FloorToInt(remaining / 60);
        int seconds = Mathf.FloorToInt(remaining % 60);

        if (remaining < 0)
        {
            timerText.color = Color.red;
        }
        else
        {
            timerText.color = Color.white;
        }

        timerText.text = $"Time: {minutes:00}:{seconds:00}";
    }
}
