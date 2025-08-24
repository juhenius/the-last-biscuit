using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Project
{
  public class Node : MonoBehaviour
  {
    [SerializeField]
    private Resource resourcePrefab;
    [SerializeField]
    private int durability = 1;
    [SerializeField]
    private ResourceType resourceType;
    [SerializeField]
    private List<GameObject> visualPrefabs;

    private int hitsTaken = 0;

    private void Awake()
    {
      var visualPrefab = visualPrefabs[Random.Range(0, visualPrefabs.Count)];
      Instantiate(visualPrefab, transform.position, Quaternion.identity, transform);
    }

    private void Start()
    {
      transform.Rotate(Vector3.up, Random.Range(0f, 360f));
    }

    private void OnEnable()
    {
      _ = DoSpawnAnimation();
    }

    public void ApplyTool()
    {
      if (hitsTaken >= durability)
      {
        return;
      }

      hitsTaken += ResolveToolStrength();
      if (hitsTaken >= durability)
      {
        BreakToResources();
      }
      else
      {
        DoToolAnimation();
      }
    }

    private int ResolveToolStrength()
    {
      return resourceType switch
      {
        ResourceType.Wood => Game.TechTree.ToolWoodStrength.IntValue,
        ResourceType.Stone => Game.TechTree.ToolStoneStrength.IntValue,
        ResourceType.Gold => Game.TechTree.ToolGoldStrength.IntValue,
        _ => 1,
      };
    }

    virtual protected async void BreakToResources()
    {
      foreach (var collider in GetComponentsInChildren<Collider>())
      {
        collider.enabled = false;
      }

      Game.ResourceManager.SpawnResource(resourcePrefab, transform.position, transform.rotation);

      await DoBreakAnimation();
      Destroy(gameObject);
    }

    virtual protected void DoToolAnimation()
    {
      Tween.ShakeLocalRotation(transform, strength: new Vector3(0, 0, 15), duration: 0.5f, frequency: 1);
    }

    virtual protected async Awaitable DoBreakAnimation()
    {
      await Tween.PositionY(transform, endValue: -1f, duration: 0.5f, ease: Ease.InSine);
    }

    virtual protected async Awaitable DoSpawnAnimation()
    {
      await Tween.PositionY(transform, startValue: -1f, endValue: 0f, duration: 1.5f, ease: Ease.OutElastic);
    }
  }
}
