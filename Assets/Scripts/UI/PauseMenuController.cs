
using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject settingsPanel;

    private void Update()
    {
        if (settingsPanel != null &&
            settingsPanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseSettings();
        }
    }

    public void OpenPauseMenu()
    {
        MGR_Audio.PlayUITap();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseMenu != null)
            pauseMenu.SetActive(true);

        Time.timeScale = 0f;
        MGR_Audio.SetPauseMusic(true);
    }

    public void ResumeGame()
    {
        MGR_Audio.PlayUITap();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        Time.timeScale = 1f;
        MGR_Audio.SetPauseMusic(false);
    }

    public void OpenSettings()
    {
        MGR_Audio.PlayUITap();

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        MGR_Audio.PlayUITap();
        GameSettings.Save();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseMenu != null)
            pauseMenu.SetActive(true);
    }

    public void SaveGame()
    {
        MGR_Audio.PlayUITap();

        if (MGR_Save.Instance != null)
        {
            MGR_Save.Instance.SaveGame();
            Debug.Log("PauseMenuController: Save requested.");
        }
        else
        {
            Debug.LogError(
                "PauseMenuController: MGR_Save is unavailable."
            );
        }
    }

    public void QuitToTitle()
    {
        MGR_Audio.PlayUITap();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        Time.timeScale = 1f;

        SaveGame();

        Debug.Log("Save and Exit requested.");

        #if UNITY_EDITOR
        EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
