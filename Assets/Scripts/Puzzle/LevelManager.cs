using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public string nextSceneName = "";
    public string mainMenuSceneName = "MainMenu";

    public bool IsComplete { get; private set; }

    private void Awake() { Instance = this; Time.timeScale = 1f; }

    public void LevelComplete()
    {
        if (IsComplete) return;
        IsComplete = true;
        if (UIManager.Instance != null) UIManager.Instance.ShowVictory();
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(string.IsNullOrEmpty(nextSceneName) ? mainMenuSceneName : nextSceneName);
    }

    public void RestartLevel() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    public void LoadMainMenu() { Time.timeScale = 1f; SceneManager.LoadScene(mainMenuSceneName); }
}