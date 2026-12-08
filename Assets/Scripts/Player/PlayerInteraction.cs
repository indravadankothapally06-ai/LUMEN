
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Transform holdPoint;

    [Header("Interaction Settings")]
    public float interactionDistance = 4f;

    [Header("Prompt Settings")]
    public int promptFontSize = 20;

    private Rigidbody heldBody;
    private Rigidbody targetBody;

    private bool previousKinematic;
    private bool previousGravity;
    private bool previousCollisionSetting;

    private GUIStyle promptStyle;
    private GUIStyle panelStyle;
    private Texture2D panelTexture;

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
    }

    private void Start()
    {
        if (playerCamera == null)
            Debug.LogError("LUMEN: Main Camera is missing from PlayerInteraction.");

        if (holdPoint == null)
            Debug.LogError("LUMEN: HoldPoint is missing from PlayerInteraction.");
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (heldBody != null)
        {
            targetBody = null;

            if (InteractPressed())
                DropObject();

            return;
        }

        FindTarget();

        if (InteractPressed())
            TryPickupObject();
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               Keyboard.current.fKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.F);
#endif
    }

    private void FindTarget()
    {
        targetBody = null;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ))
        {
            Rigidbody body = hit.collider.GetComponentInParent<Rigidbody>();

            if (body == null)
                return;

            if (body.CompareTag("Movable"))
                targetBody = body;
        }
    }

    private void TryPickupObject()
    {
        if (targetBody == null || holdPoint == null)
            return;

        heldBody = targetBody;
        targetBody = null;

        previousKinematic = heldBody.isKinematic;
        previousGravity = heldBody.useGravity;
        previousCollisionSetting = heldBody.detectCollisions;

        heldBody.linearVelocity = Vector3.zero;
        heldBody.angularVelocity = Vector3.zero;

        heldBody.isKinematic = true;
        heldBody.useGravity = false;
        heldBody.detectCollisions = false;

        heldBody.transform.SetParent(holdPoint, false);
        heldBody.transform.localPosition = Vector3.zero;
        heldBody.transform.localRotation = Quaternion.identity;

        Debug.Log("LUMEN: Object picked up.");
    }

    private void DropObject()
    {
        if (heldBody == null)
            return;

        Rigidbody body = heldBody;
        heldBody = null;

        // Preserve the current world position while detaching.
        Vector3 dropPosition = body.position;
        Quaternion dropRotation = body.rotation;

        body.transform.SetParent(null, true);

        body.position = dropPosition;
        body.rotation = dropRotation;

        // Restore the original physics settings.
        body.isKinematic = previousKinematic;
        body.useGravity = previousGravity;
        body.detectCollisions = previousCollisionSetting;

        // Do not throw the object forward.
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;

        body.WakeUp();

        Debug.Log("LUMEN: Object dropped.");
    }

    private void CreatePromptStyles()
    {
        if (promptStyle != null && panelStyle != null)
            return;

        promptStyle = new GUIStyle(GUI.skin.label);
        promptStyle.fontSize = promptFontSize;
        promptStyle.fontStyle = FontStyle.Bold;
        promptStyle.alignment = TextAnchor.MiddleCenter;
        promptStyle.normal.textColor = Color.white;

        panelTexture = new Texture2D(1, 1);
        panelTexture.SetPixel(
            0,
            0,
            new Color(0.015f, 0.04f, 0.09f, 0.9f)
        );
        panelTexture.Apply();

        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = panelTexture;
    }

    private void OnGUI()
    {
        if (Time.timeScale == 0f)
            return;

        if (heldBody == null && targetBody == null)
            return;

        if (promptStyle == null || panelStyle == null)
            CreatePromptStyles();

        string message = heldBody != null
            ? "F  -  DROP OBJECT"
            : "F  -  PICK UP OBJECT";

        float width = 340f;
        float height = 50f;

        Rect panelRect = new Rect(
            (Screen.width - width) / 2f,
            Screen.height - 90f,
            width,
            height
        );

        GUI.Box(panelRect, GUIContent.none, panelStyle);
        GUI.Label(panelRect, message, promptStyle);
    }

    private void OnDestroy()
    {
        if (panelTexture != null)
            Destroy(panelTexture);
    }
}
