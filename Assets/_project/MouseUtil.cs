using UnityEngine;
using UnityEngine.InputSystem;

namespace Project
{
  public class MouseUtil
  {
    private static Plane groundPlane = new(Vector3.up, Vector3.zero);

    public static Vector3 GetCurrentMousePositionInWorld(Camera camera = null)
    {
      if (camera == null)
      {
        camera = Camera.main;
      }

      Vector2 mousePosition = Mouse.current.position.ReadValue();
      Ray ray = camera.ScreenPointToRay(mousePosition);

      if (groundPlane.Raycast(ray, out float distance))
      {
        return ray.GetPoint(distance);
      }

      return Vector3.zero;
    }
  }
}
