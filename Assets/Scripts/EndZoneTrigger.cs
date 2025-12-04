using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndZoneTrigger : MonoBehaviour
{
    public string menuSceneName = "HomeScene";
    public GameStatsManager statsManager;
    public TMP_Text endMsg;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (statsManager != null && !statsManager.GameEnded)
            {
                statsManager.EndGame();
                endMsg.gameObject.SetActive(true);
                StartCoroutine(EndSequence());
            }
        }
    }

    private System.Collections.IEnumerator EndSequence()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(menuSceneName);
    }
}
