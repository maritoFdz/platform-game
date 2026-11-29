using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private string mainMenuName;
    [SerializeField] private StatsChannel statsChannel;

    public void Continue()
    {
        if (PauseManager.instance != null) PauseManager.instance.UnpauseGame();
    }    

    public void GoSettings()
    {
        if (PauseManager.instance != null) PauseManager.instance.ChangeToSettingsUI();
    }

    public void ReturnToMenu()
    {
        if (PauseManager.instance != null) PauseManager.instance.UnpauseGame();
        if (statsChannel != null)
        {
            statsChannel.ResetLocalStats();
            statsChannel.SaveGlobalStats();
        }
        SceneManager.LoadScene(mainMenuName);
    }
}
