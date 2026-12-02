
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject settingsPanel;

    public void OpenPauseMenu()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        MGR_Audio.SetPauseMusic(true);
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        MGR_Audio.SetPauseMusic(false);
    }

    public void OpenSettings()
    {
        pauseMenu.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pauseMenu.SetActive(true);
    }

    public void SaveGame()
    {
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
