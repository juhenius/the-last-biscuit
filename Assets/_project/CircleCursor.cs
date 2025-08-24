using UnityEngine;

namespace Project
{
  [RequireComponent(typeof(LineRenderer))]
  public class CircleCursor : MonoBehaviour
  {
    public float Radius
    {
      get => radius;
      set
      {
        if (radius != value)
        {
          radius = value;
          Recalculate();
        }
      }
    }
    private LineRenderer lineRenderer;
    private float radius = 0.5f;
    private readonly float detailMultiplier = 5f;

    private void Awake()
    {
      lineRenderer = GetComponent<LineRenderer>();
    }

    private void Start()
    {
      Recalculate();
    }

    private void Recalculate()
    {
      int segments = Mathf.CeilToInt(2 * Mathf.PI * radius * detailMultiplier);
      lineRenderer.positionCount = segments;
      lineRenderer.loop = true;

      float angle = 0f;
      for (int i = 0; i < segments; i++)
      {
        float x = Mathf.Cos(Mathf.Deg2Rad * angle) * Radius;
        float z = Mathf.Sin(Mathf.Deg2Rad * angle) * Radius;
        Vector3 point = new(x, 0f, z);

        lineRenderer.SetPosition(i, point);
        angle += 360f / segments;
      }
    }
  }
}
