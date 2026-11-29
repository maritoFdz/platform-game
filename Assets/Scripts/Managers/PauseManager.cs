using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static PauseManager instance;

    [SerializeField] private Canvas settingsUI;
    [SerializeField] private Canvas pauseUI;

    private Canvas currentUI;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        Time.timeScale = 1f;
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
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
        if (pauseUI != null && settingsUI != null)
        {
            settingsUI.gameObject.SetActive(false);
            pauseUI.gameObject.SetActive(true);
            currentUI = pauseUI;
        }
    }

    public void ChangeToSettingsUI()
    {
        if (pauseUI != null && settingsUI != null)
        {
            pauseUI.gameObject.SetActive(false);
            settingsUI.gameObject.SetActive(true);
            currentUI = settingsUI;
        }
    }

    public void DisableAllMenus()
    {
        if (pauseUI != null && settingsUI != null)
        {
            pauseUI.gameObject.SetActive(false);
            settingsUI.gameObject.SetActive(false);
            currentUI = null;
        }
    }
}