using System.Threading;
using UnityEngine;

namespace Project
{
  public interface IWork
  {
    public string Name { get; }
    public Vector3 Position { get; }
    public bool IsDone { get; }
    public Awaitable ExecuteAsync(Worker worker, CancellationToken token);
  }
}
