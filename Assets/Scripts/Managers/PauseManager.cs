using UnityEngine;
using UnityEngine.EventSystems;

public class PauseManager : MonoBehaviour
{
    public static PauseManager instance;

    [SerializeField] private SettingsMenuUI settingsUI;
    [SerializeField] private PauseMenuUI pauseUI;

    private MonoBehaviour currentUI;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (settingsUI != null) settingsUI.gameObject.SetActive(false);
        if (pauseUI != null) pauseUI.gameObject.SetActive(false);
    }

    public void PauseGame()
    {
        if (IsPaused) return;
        IsPaused = true;
        Time.timeScale = 0f;
        ChangeToPauseUI();
        if (PlayerSwitchManager.instance != null)
        {
            PlayerSwitchManager.instance.DisableAll();
            PlayerSwitchManager.instance.EnableUIMap();
        }
    }

    public void UnpauseGame()
    {
        if (SliderBehaviour.IsEditing) return;
        if (!IsPaused) return;
        if (currentUI != pauseUI)
        {
            ChangeToPauseUI();
            return;
        }

        IsPaused = false;
        Time.timeScale = 1f;
        DisableAllMenus();
        if (PlayerSwitchManager.instance != null)
        {
            PlayerSwitchManager.instance.DisableUIMap();
            PlayerSwitchManager.instance.EnableAll();
        }
    }

    public void ChangeToPauseUI()
    {
        if (pauseUI == null || currentUI == pauseUI) return;
        if (settingsUI != null) settingsUI.gameObject.SetActive(false);
        pauseUI.gameObject.SetActive(true);
        pauseUI.PreselectButton();
        currentUI = pauseUI;
    }

    public void ChangeToSettingsUI()
    {
        if (settingsUI == null || currentUI == settingsUI) return;
        if (pauseUI != null) pauseUI.gameObject.SetActive(false);
        settingsUI.gameObject.SetActive(true);
        settingsUI.PreselectButton();
        currentUI = settingsUI;
    }

    public void DisableAllMenus()
    {
        if (pauseUI != null)
        {
            pauseUI.ResetSelection();
            pauseUI.gameObject.SetActive(false);
        }
        if (settingsUI != null) settingsUI.gameObject.SetActive(false);
        currentUI = null;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
}