using PrimeTween;
using UnityEngine;

namespace Project
{
  public class Resource : MonoBehaviour
  {
    [SerializeField]
    private ResourceType resourceType;
    [SerializeField]
    private int amount = 1;
    [SerializeField]
    private float collectDurationMultiplier = 1;

    private IWork work;

    public ResourceType ResourceType => resourceType;
    public int AmountRemaining { get; set; }
    public float CollectDurationMultiplier => collectDurationMultiplier;

    private void OnEnable()
    {
      AmountRemaining = amount * GetDropMultiplier();
      work = new CollectResource(this);

      for (int i = 0; i < AmountRemaining; ++i)
      {
        Game.WorkerManager.RegisterWork(work);
      }
    }

    private void OnDisable()
    {
      Game.WorkerManager.UnregisterWork(work);
      work = null;
    }

    public async void Despawn()
    {
      await Tween.PositionY(transform, endValue: -1f, duration: 1.5f, ease: Ease.InSine);
      Destroy(gameObject);
    }

    private int GetDropMultiplier()
    {
      return resourceType switch
      {
        ResourceType.Wood => Game.TechTree.WoodResourceDropMultiplier.IntValue,
        ResourceType.Stone => Game.TechTree.StoneResourceDropMultiplier.IntValue,
        ResourceType.Gold => Game.TechTree.GoldResourceDropMultiplier.IntValue,
        _ => 1,
      };
    }
  }
}
