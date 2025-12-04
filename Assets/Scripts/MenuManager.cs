using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject mainPnl;
    public GameObject settingsPnl;

    void Start()
    {
        showHome();
    }

    public void showHome()
    {
        mainPnl.SetActive(true);
        settingsPnl.SetActive(false);
    }

    public void showSettings()
    {
        mainPnl.SetActive(false);
        settingsPnl.SetActive(true);
    }
    
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}
