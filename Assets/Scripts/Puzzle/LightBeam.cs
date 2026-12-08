using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LightBeam : MonoBehaviour
{
    [SerializeField] private int maxReflections = 5;
    [SerializeField] private float maxDistance = 50f;
    [SerializeField] private LayerMask hitMask = ~0;

    private LineRenderer line;
    private readonly List<Vector3> points = new List<Vector3>();

    private void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
    }

    private void Update()
    {
        points.Clear();
        Vector3 origin = transform.position;
        Vector3 dir = transform.forward;
        points.Add(origin);

        for (int i = 0; i <= maxReflections; i++)
        {
            if (Physics.Raycast(origin, dir, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
            {
                points.Add(hit.point);

                if (hit.collider.GetComponent<MirrorSurface>() != null)
                {
                    dir = Vector3.Reflect(dir, hit.normal);
                    origin = hit.point + dir * 0.01f;
                    continue;
                }

                LightReceiver receiver = hit.collider.GetComponent<LightReceiver>();
                if (receiver != null) receiver.Hit();
                break;
            }

            points.Add(origin + dir * maxDistance);
            break;
        }

        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());
    }
}