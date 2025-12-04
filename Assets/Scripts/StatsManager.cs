using UnityEngine;
using TMPro;
using System.Globalization;

public class StatsManager : MonoBehaviour
{
    [Header("UI Text Fields")]
    public TMP_Text totalScoreTxt;
    public TMP_Text bestTimeTxt;
    public TMP_Text playsTxt;
    void Start()
    {
        loadStats();
    }

    
    public void ResetStats()
    {
        
        PlayerPrefs.SetInt("TotalScore", 0);
        PlayerPrefs.SetInt("NumberOfPlays", 0);
        PlayerPrefs.SetFloat("BestTime", 0f);
        PlayerPrefs.Save();
        loadStats();
    }

    void loadStats()
    {
        int totalScore = PlayerPrefs.GetInt("TotalScore", 0);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
        int plays = PlayerPrefs.GetInt("NumberOfPlays", 0);

        totalScoreTxt.text = "" + totalScore;
        playsTxt.text = "" + plays;
        if (bestTime > 0)
            bestTimeTxt.text = "" + bestTime.ToString("F2") + "s";
        else
            bestTimeTxt.text = "0.00";
    }
    
}