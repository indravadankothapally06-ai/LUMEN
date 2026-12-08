
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject victoryPanel;

    private bool paused;

    // Allows other scripts to check whether the game is paused.
    public bool IsPaused
    {
        get { return paused; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Another UIManager already exists.");
            return;
        }

        Instance = this;

        paused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    private void Update()
    {
        if (EscapePressed())
        {
            if (victoryPanel == null || !victoryPanel.activeSelf)
            {
                SetPaused(!paused);
            }
        }
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void SetPaused(bool value)
    {
        if (victoryPanel != null && victoryPanel.activeSelf && value)
            return;

        paused = value;
        Time.timeScale = value ? 0f : 1f;

        if (pausePanel != null)
            pausePanel.SetActive(value);

        Cursor.lockState = value
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = value;
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void ShowVictory()
    {
        paused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("UIManager: Victory Panel is not assigned.");
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.RestartLevel();
        else
            Debug.LogWarning("UIManager: LevelManager not found.");
    }

    public void NextLevel()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.LoadNextLevel();
        else
            Debug.LogWarning("UIManager: LevelManager not found.");
    }

    public void MainMenu()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.LoadMainMenu();
        else
            Debug.LogWarning("UIManager: LevelManager not found.");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }
}
