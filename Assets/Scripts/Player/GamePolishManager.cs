
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GamePolishManager : MonoBehaviour
{
    [Header("Instructions")]
    public bool showInstructionsAtStart = true;

    [Header("Hints")]
    public string[] hints =
    {
        "Explore the room and look for objects you can interact with.",
        "Look at a movable object and press F to pick it up.",
        "Move close to a mirror and use Q or E to rotate it.",
        "Move close to a switch and press E to activate it."
    };

    [Header("Feedback")]
    public float hintDuration = 5f;

    private bool instructionsVisible;
    private bool levelCompleted;
    private int hintIndex;
    private string currentHint = "";
    private float hintTimer;

    private void Start()
    {
        instructionsVisible = showInstructionsAtStart;
    }

    private void Update()
    {
        if (KeyPressed(KeyCode.I) && !levelCompleted)
            instructionsVisible = !instructionsVisible;

        if (KeyPressed(KeyCode.H) && !levelCompleted)
            ShowNextHint();

        if (hintTimer > 0f)
            hintTimer -= Time.unscaledDeltaTime;
    }

    private bool KeyPressed(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null)
            return false;

        if (key == KeyCode.I)
            return Keyboard.current.iKey.wasPressedThisFrame;

        if (key == KeyCode.H)
            return Keyboard.current.hKey.wasPressedThisFrame;

        return false;
#else
        return Input.GetKeyDown(key);
#endif
    }

    public void ShowNextHint()
    {
        if (hints == null || hints.Length == 0)
            return;

        currentHint = hints[hintIndex];
        hintIndex = (hintIndex + 1) % hints.Length;
        hintTimer = hintDuration;
    }

    public void ShowHint(string message)
    {
        currentHint = message;
        hintTimer = hintDuration;
    }

    public void CompleteLevel()
    {
        if (levelCompleted)
            return;

        levelCompleted = true;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowVictory();
        }
        else
        {
            Debug.LogWarning("GamePolishManager: UIManager not found.");
        }
    }

    [ContextMenu("Test Level Completion")]
    public void TestLevelCompletion()
    {
        CompleteLevel();
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 18;

        if (instructionsVisible && !levelCompleted)
        {
            GUI.Box(new Rect(15, 15, 310, 190),
                    "PLAYER INSTRUCTIONS");

            GUI.Label(new Rect(30, 50, 280, 25), "WASD - Move");
            GUI.Label(new Rect(30, 75, 280, 25), "Shift - Sprint");
            GUI.Label(new Rect(30, 100, 280, 25), "Space - Jump");
            GUI.Label(new Rect(30, 125, 280, 25), "F - Pick up / Drop");
            GUI.Label(new Rect(30, 150, 280, 25), "Q / E - Rotate mirror");
            GUI.Label(new Rect(30, 175, 280, 25),
                      "I - Instructions | H - Hint");
        }

        if (hintTimer > 0f && !levelCompleted)
        {
            GUI.Box(
                new Rect(Screen.width / 2f - 230,
                         Screen.height - 100, 460, 60),
                "HINT: " + currentHint
            );
        }
    }
}
