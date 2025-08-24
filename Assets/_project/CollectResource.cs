using System.Threading;
using UnityEngine;

namespace Project
{
  public class CollectResource : IWork
  {
    private readonly Resource target;

    public string Name => "CollectResource";

    public Vector3 Position => target.transform.position;

    public bool IsDone { get; private set; }

    public CollectResource(Resource target)
    {
      this.target = target;
    }

    public async Awaitable ExecuteAsync(Worker worker, CancellationToken token)
    {
      if (target == null)
      {
        return;
      }

      var collectDuration = 0.4f * Game.TechTree.WorkerCollectSpeed.FloatValue * target.CollectDurationMultiplier;
      await Awaitable.WaitForSecondsAsync(collectDuration, token);

      if (target.AmountRemaining > 0)
      {
        worker.ResourceInventory.Add(target.ResourceType, 1);
        target.AmountRemaining -= 1;
      }

      if (target.AmountRemaining <= 0)
      {
        Object.Destroy(target.gameObject);
      }

      IsDone = true;
    }
  }
}
