using System.Threading;
using UnityEngine;

namespace Project
{
  public class WalkToLocation : IWork
  {
    private Vector3 destination;

    public string Name => "WalkToLocation";

    public Vector3 Position { get; private set; }

    public bool IsDone { get; private set; }

    public WalkToLocation(Vector3 destination)
    {
      Position = destination;
    }

    public async Awaitable ExecuteAsync(Worker worker, CancellationToken token)
    {
      await worker.WalkTo(Position, token);
      IsDone = true;
    }
  }
}
