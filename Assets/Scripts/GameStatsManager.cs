using UnityEngine;

public class GameStatsManager : MonoBehaviour
{
    private int sessionScore = 0;
    private float sessionTime = 0f;
    private bool gameEnded = false;

    public float maxTime = 120f; //2 minutes

    public float SessionTime => sessionTime;
    public int SessionScore => sessionScore;
    public bool GameEnded => gameEnded;

    void Update()
    {
        if (!gameEnded)
        {
            sessionTime += Time.deltaTime;
        }
    }

    public void EndGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        //Calculate score based on remaining time
        int timeRemaining = Mathf.RoundToInt(maxTime - sessionTime);
        sessionScore = Mathf.Max(timeRemaining, 0);//no negative scores

        int totalScore = PlayerPrefs.GetInt("TotalScore", 0);
        int numberOfPlays = PlayerPrefs.GetInt("NumberOfPlays", 0);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);

        totalScore += sessionScore;
        numberOfPlays += 1;

        if (sessionTime > 0f && (bestTime == 0f || sessionTime < bestTime))
        {
            bestTime = sessionTime;
        }

        PlayerPrefs.SetInt("TotalScore", totalScore);
        PlayerPrefs.SetInt("NumberOfPlays", numberOfPlays);
        PlayerPrefs.SetFloat("BestTime", bestTime);
        PlayerPrefs.Save();
    }
}
