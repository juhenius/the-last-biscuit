using System.Threading;
using UnityEngine;

namespace Project
{
  public class Sleep : IWork
  {
    public string Name => "Sleep";
    public Vector3 Position => Game.Campsite.SleepPoint;
    public bool IsDone { get; private set; }
    public async Awaitable ExecuteAsync(Worker worker, CancellationToken token)
    {
      worker.HideVisuals();

      while (Game.TimeOfDay.IsNight)
      {
        await Awaitable.WaitForSecondsAsync(0.1f, token);
      }

      worker.ShowVisuals();

      IsDone = true;
    }
  }
}
