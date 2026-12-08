using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MirrorRotator : MonoBehaviour
{
    public float reach = 3f;
    public float step = 15f;
    public float turnSpeed = 180f;

    private Transform player;
    private float targetYaw;
    private bool near;

    private void Start()
    {
        targetYaw = Mathf.Round(transform.eulerAngles.y / step) * step;
    }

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
        if (near)
        {
            if (KeyPressed(true)) targetYaw -= step;
            if (KeyPressed(false)) targetYaw += step;
        }
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0, targetYaw, 0), turnSpeed * Time.deltaTime);
    }

    private bool KeyPressed(bool q)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        return q ? Keyboard.current.qKey.wasPressedThisFrame : Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(q ? KeyCode.Q : KeyCode.E);
#endif
    }

    private void OnGUI()
    {
        if (!near) return;
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(Screen.width / 2f - 150, Screen.height - 50, 400, 40), "Press Q / E to rotate mirror");
    }
}