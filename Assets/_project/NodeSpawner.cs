using UnityEngine;

namespace Project
{
  public class NodeSpawner : MonoBehaviour
  {
    private Node current;

    public void Respawn()
    {
      if (current != null)
      {
        return;
      }

      var prefab = Game.ResourceManager.GetNodeToSpawnForLocation(transform.position);
      if (prefab != null)
      {
        current = Instantiate(prefab, transform.position, transform.rotation, transform);
      }
    }
  }
}
