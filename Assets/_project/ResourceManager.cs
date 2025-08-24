using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project
{
  public class ResourceManager : MonoBehaviour
  {
    [SerializeField]
    private List<Node> nodePrefabs;

    public Transform Root => transform;

    public Node GetNodeToSpawnForLocation(Vector3 location)
    {
      float multiplier = 0.25f;
      float offsetX = 12f;
      float offsetZ = -23f;
      float value = Mathf.Clamp01(Mathf.PerlinNoise(location.x * multiplier + offsetX, location.z * multiplier + offsetZ));

      int emptySpawnRate = Math.Max(0, 4 - Game.TechTree.WoodSpawnRate.IntValue);
      int totalSpawnRate = emptySpawnRate
        + Game.TechTree.WoodSpawnRate.IntValue
        + Game.TechTree.StoneSpawnRate.IntValue
        + Game.TechTree.GoldSpawnRate.IntValue;
      int spawnValue = Mathf.Clamp(Mathf.FloorToInt(value * totalSpawnRate), 0, totalSpawnRate);

      if (spawnValue < Game.TechTree.WoodSpawnRate.IntValue)
      {
        return nodePrefabs[0];
      }
      spawnValue -= Game.TechTree.WoodSpawnRate.IntValue;

      if (spawnValue < Game.TechTree.StoneSpawnRate.IntValue)
      {
        return nodePrefabs[1];
      }
      spawnValue -= Game.TechTree.StoneSpawnRate.IntValue;

      if (spawnValue < Game.TechTree.GoldSpawnRate.IntValue)
      {
        return nodePrefabs[2];
      }

      return null;
    }

    public void RespawnNodes()
    {
      foreach (var spawner in Game.NodeLocator.GetAllNodeSpawners())
      {
        spawner.Respawn();
      }
    }

    public void DespawnUncollectedResources()
    {
      foreach (var resource in GetAllResources())
      {
        resource.Despawn();
      }
    }

    private Resource[] GetAllResources()
    {
      return GetComponentsInChildren<Resource>();
    }

    internal void SpawnResource(Resource resourcePrefab, Vector3 position, Quaternion rotation)
    {
      Instantiate(resourcePrefab, position, rotation, Root);
    }
  }
}
