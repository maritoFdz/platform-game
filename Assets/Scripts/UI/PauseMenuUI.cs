using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private string mainMenuName;
    [SerializeField] private StatsChannel statsChannel;
    [SerializeField] private GameObject firstSelection;

    private GameObject lastSelection;

    public void Continue()
    {
        if (PauseManager.instance != null) PauseManager.instance.UnpauseGame();
    }

    public void GoSettings()
    {
        lastSelection = EventSystem.current.currentSelectedGameObject;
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

    public void PreselectButton()
    {
        if (EventSystem.current == null || firstSelection == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(lastSelection == null ? firstSelection : lastSelection);
    }

    public void ResetSelection()
    {
        lastSelection = firstSelection;
    }
}
