using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject victoryPanel;

    private bool paused;

    private void Awake()
    {
        Instance = this;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
    }

    private void Update()
    {
        if (EscapePressed() && (victoryPanel == null || !victoryPanel.activeSelf))
            SetPaused(!paused);
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = value ? 0f : 1f;
        if (pausePanel != null) pausePanel.SetActive(value);
    }

    public void ShowVictory()
    {
        if (victoryPanel != null) victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume() { SetPaused(false); }
    public void Restart() { if (LevelManager.Instance != null) LevelManager.Instance.RestartLevel(); }
    public void NextLevel() { if (LevelManager.Instance != null) LevelManager.Instance.LoadNextLevel(); }
    public void MainMenu() { if (LevelManager.Instance != null) LevelManager.Instance.LoadMainMenu(); }
}