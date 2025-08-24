using UnityEngine;

namespace Project
{
  public static class AwaitableUtils
  {
    static readonly AwaitableCompletionSource completionSource = new();

    public static Awaitable CompletedAwaitable
    {
      get
      {
        completionSource.SetResult();
        var awaitable = completionSource.Awaitable;
        completionSource.Reset();
        return awaitable;
      }
    }
  }
}