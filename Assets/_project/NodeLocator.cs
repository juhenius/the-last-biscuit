using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

namespace Project
{
  public class NodeLocator : MonoBehaviour
  {
    private static readonly Collider[] results = new Collider[300];
    private int resourcesMask;
    private List<NodeSpawner> nodeSpawners;

    private void Awake()
    {
      resourcesMask = 1 << LayerMask.NameToLayer("Nodes");
    }

    public int GetNodes(Vector3 position, float radius, Node[] output)
    {
      int count = Physics.OverlapSphereNonAlloc(position, radius, results, resourcesMask);
      int resourceCount = 0;

      for (int i = 0; i < count; i++)
      {
        if (results[i].TryGetComponent<Node>(out var resource))
        {
          output[resourceCount++] = resource;
        }
      }

      return resourceCount;
    }

    public List<Node> GetAllNodes()
    {
      return GetComponentsInChildren<Node>().ToList();
    }

    public ReadOnlyCollection<NodeSpawner> GetAllNodeSpawners()
    {
      nodeSpawners ??= GetComponentsInChildren<NodeSpawner>().ToList();
      return nodeSpawners.AsReadOnly();
    }
  }
}
