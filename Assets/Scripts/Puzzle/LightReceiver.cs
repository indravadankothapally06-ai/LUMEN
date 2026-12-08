using UnityEngine;

public class LightReceiver : MonoBehaviour
{
    [SerializeField] private Color offColor = new Color(0.25f, 0.25f, 0.28f);
    [SerializeField] private Color onColor = new Color(0.2f, 1f, 0.4f);

    private bool hitThisFrame;
    private Renderer rend;

    public bool IsLit { get; private set; }

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        SetColor(offColor, false);
    }

    public void Hit() { hitThisFrame = true; }

    private void LateUpdate()
    {
        if (hitThisFrame != IsLit)
        {
            IsLit = hitThisFrame;
            SetColor(IsLit ? onColor : offColor, IsLit);
        }
        hitThisFrame = false;
    }

    private void SetColor(Color c, bool glow)
    {
        if (rend == null) return;
        Material m = rend.material;
        m.color = c;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", glow ? c * 2.5f : Color.black);
    }
}