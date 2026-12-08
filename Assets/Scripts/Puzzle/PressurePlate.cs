using System.Collections.Generic;
using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private Color offColor = Color.gray;
    [SerializeField] private Color onColor = Color.cyan;

    private readonly HashSet<Collider> touching = new HashSet<Collider>();
    private Renderer rend;

    public bool IsPressed { get; private set; }

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        UpdateColor();
    }

    private void OnTriggerEnter(Collider other) { touching.Add(other); }
    private void OnTriggerExit(Collider other) { touching.Remove(other); }

    private void Update()
    {
        touching.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);

        bool pressed = touching.Count > 0;
        if (pressed != IsPressed)
        {
            IsPressed = pressed;
            UpdateColor();
        }
    }

    private void UpdateColor()
    {
        if (rend != null) rend.material.color = IsPressed ? onColor : offColor;
    }
}