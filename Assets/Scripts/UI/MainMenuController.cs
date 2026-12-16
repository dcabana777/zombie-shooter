using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Button handlers for the title screen.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string fallbackGameplaySceneName = "Gameplay";

    public void PlayGame()
    {
        GameAudioController.PlayButtonClick();
        Time.timeScale = 1f;

        if (RunManager.Instance != null)
            RunManager.Instance.BeginNewRun();
        else
            SceneManager.LoadScene(fallbackGameplaySceneName);
    }

    public void QuitGame()
    {
        GameAudioController.PlayButtonClick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
