using System.Threading;
using UnityEngine;

namespace Project
{
  public class DepositResources : IWork
  {
    public string Name => "DepositResources";
    public Vector3 Position => Game.Campsite.DropOffPoint;
    public bool IsDone { get; private set; }
    public async Awaitable ExecuteAsync(Worker worker, CancellationToken token)
    {
      if (worker.ResourceInventory.TotalAmount > 0)
      {
        var depositDuration = 0.4f * Game.TechTree.WorkerDepositSpeed.FloatValue;

        foreach (var type in worker.ResourceInventory.Types)
        {
          while (!token.IsCancellationRequested && worker.ResourceInventory.GetAmount(type) > 0)
          {
            await Awaitable.WaitForSecondsAsync(depositDuration, token);
            Game.Run.Stockpile.Add(type, worker.ResourceInventory.GetAmount(type) * GetMultiplier(type));
            worker.ResourceInventory.Remove(type, 1);
          }
        }
      }

      IsDone = true;
    }

    private int GetMultiplier(ResourceType type)
    {
      return type switch
      {
        ResourceType.Wood => Game.TechTree.WoodDepositMultiplier.IntValue,
        ResourceType.Stone => Game.TechTree.StoneDepositMultiplier.IntValue,
        ResourceType.Gold => Game.TechTree.GoldDepositMultiplier.IntValue,
        _ => 1,
      };
    }
  }
}
