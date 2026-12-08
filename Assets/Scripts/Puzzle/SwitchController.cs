using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SwitchController : MonoBehaviour
{
    public float reach = 2.5f;
    [SerializeField] private Color offColor = Color.red;
    [SerializeField] private Color onColor = Color.green;

    private Transform player;
    private Renderer rend;
    private bool near;

    public bool IsOn { get; private set; }

    private void Awake() { rend = GetComponent<Renderer>(); UpdateColor(); }

    private void Update()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        near = false;
        if (player != null && Time.timeScale > 0f)
        {
            Vector3 a = player.position; a.y = 0;
            Vector3 b = transform.position; b.y = 0;
            near = Vector3.Distance(a, b) <= reach;
        }
        if (near && InteractPressed()) { IsOn = !IsOn; UpdateColor(); }
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OnGUI()
    {
        if (!near) return;
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(Screen.width / 2f - 150, Screen.height - 90, 400, 40), "Press E to use switch");
    }

    private void UpdateColor() { if (rend != null) rend.material.color = IsOn ? onColor : offColor; }
}