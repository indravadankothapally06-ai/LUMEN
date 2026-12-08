
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    [Header("Settings")]
    [Range(0.01f, 1f)]
    public float mouseSensitivity = 0.12f;

    [Range(0f, 1f)]
    public float volume = 1f;

    [Header("Feedback")]
    public float messageDuration = 5f;

    private SimplePlayer player;
    private string feedbackMessage = "";
    private float messageTimer;

    private void Start()
    {
        player = FindFirstObjectByType<SimplePlayer>();
        ApplySettings();
    }

    private void Update()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.unscaledDeltaTime;
        }
    }

    public void ApplySettings()
    {
        AudioListener.volume = volume;

        if (player == null)
        {
            player = FindFirstObjectByType<SimplePlayer>();
        }

        if (player != null)
        {
            player.mouseSensitivity = mouseSensitivity;
        }
    }

    public void SetMouseSensitivity(float value)
    {
        mouseSensitivity = Mathf.Clamp(value, 0.01f, 1f);
        ApplySettings();
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        ApplySettings();
    }

    public void ShowPuzzleSolved()
    {
        ShowMessage("Puzzle Solved!");
    }

    public void ShowHint(string hint)
    {
        ShowMessage(hint);
    }

    public void ShowMessage(string message)
    {
        feedbackMessage = message;
        messageTimer = messageDuration;
    }

    [ContextMenu("Test Puzzle Solved Feedback")]
    public void TestPuzzleSolvedFeedback()
    {
        ShowPuzzleSolved();
    }

    private void OnGUI()
    {
        UIManager manager = UIManager.Instance;

        if (manager != null && manager.IsPaused)
        {
            GUI.Box(
                new Rect(Screen.width - 290, Screen.height / 2f - 110, 270, 220),
                "GAME SETTINGS"
            );

            GUILayout.BeginArea(
                new Rect(Screen.width - 275, Screen.height / 2f - 75, 240, 170)
            );

            GUILayout.Label(
                "Mouse Sensitivity: " + mouseSensitivity.ToString("F2")
            );

            float newSensitivity = GUILayout.HorizontalSlider(
                mouseSensitivity, 0.01f, 1f
            );

            if (!Mathf.Approximately(newSensitivity, mouseSensitivity))
            {
                SetMouseSensitivity(newSensitivity);
            }

            GUILayout.Space(25);

            GUILayout.Label("Volume: " + volume.ToString("F2"));

            float newVolume = GUILayout.HorizontalSlider(
                volume, 0f, 1f
            );

            if (!Mathf.Approximately(newVolume, volume))
            {
                SetVolume(newVolume);
            }

            GUILayout.EndArea();
        }

        // Display larger puzzle feedback message.
        if (messageTimer > 0f && Time.timeScale > 0f)
        {
            GUIStyle messageStyle = new GUIStyle(GUI.skin.box);
            messageStyle.fontSize = 24;
            messageStyle.fontStyle = FontStyle.Bold;
            messageStyle.alignment = TextAnchor.MiddleCenter;
            messageStyle.normal.textColor = Color.white;

            GUI.Box(
                new Rect(
                    Screen.width / 2f - 250,
                    40,
                    500,
                    80
                ),
                feedbackMessage,
                messageStyle
            );
        }
    }
}
