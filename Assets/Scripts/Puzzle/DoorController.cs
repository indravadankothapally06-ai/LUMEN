using UnityEngine;

public class DoorController : MonoBehaviour
{
    public LightReceiver[] receivers;
    public PressurePlate[] plates;
    public SwitchController[] switches;
    public float openHeight = 4.2f;
    public float speed = 3f;

    private Vector3 closedPosition;

    private void Start() { closedPosition = transform.position; }

    private bool AllSatisfied()
    {
        bool any = false;
        if (receivers != null) foreach (var r in receivers) { if (r == null) continue; any = true; if (!r.IsLit) return false; }
        if (plates != null) foreach (var p in plates) { if (p == null) continue; any = true; if (!p.IsPressed) return false; }
        if (switches != null) foreach (var s in switches) { if (s == null) continue; any = true; if (!s.IsOn) return false; }
        return any;
    }

    private void Update()
    {
        Vector3 target = AllSatisfied() ? closedPosition + Vector3.up * openHeight : closedPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }
}