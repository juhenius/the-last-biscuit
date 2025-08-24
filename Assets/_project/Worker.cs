using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.AI;

namespace Project
{
  [RequireComponent(typeof(NavMeshAgent))]
  public class Worker : MonoBehaviour
  {
    private class QueuedWork
    {
      public readonly IWork work;
      public readonly AwaitableCompletionSource acs;
      public readonly CancellationToken token;

      public QueuedWork(IWork work, AwaitableCompletionSource acs, CancellationToken token)
      {
        this.work = work;
        this.acs = acs;
        this.token = token;
      }
    }

    [SerializeField]
    private GameObject visuals;
    private NavMeshAgent agent;
    private CancellationTokenSource currentWorkTokenSource;
    private QueuedWork currentWork;
    private readonly LinkedList<QueuedWork> workQueue = new();

    private int InventoryCapacity => Game.TechTree.WorkerInventoryCapacity.IntValue;
    public ResourceInventory ResourceInventory { get; private set; } = new();

    public bool IsWorking => currentWork != null;
    public bool IsInventoryFull => ResourceInventory.TotalAmount >= InventoryCapacity;

    private void Awake()
    {
      agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
      if (!IsWorking)
      {
        if (TryGetNextWork(out var work))
        {
          Game.WorkerManager.UnregisterIdleWorker(this);
          _ = PerformWork(work);
        }
        else
        {
          Game.WorkerManager.RegisterIdleWorker(this);
        }
      }
    }

    private void OnEnable()
    {
      Game.WorkerManager.RegisterWorker(this);
    }

    private void OnDisable()
    {
      Game.WorkerManager.UnregisterWorker(this);
    }

    public void HideVisuals()
    {
      visuals.SetActive(false);
    }

    public void ShowVisuals()
    {
      visuals.SetActive(true);
    }

    private bool TryGetNextWork(out QueuedWork result)
    {
      if (IsInventoryFull)
      {
        QueueWork(new DepositResources());
      }

      if (workQueue.Count > 0)
      {
        result = workQueue.First.Value;
        workQueue.RemoveFirst();
        return true;
      }

      result = null;
      return false;
    }

    public Awaitable QueueWork(IWork work, CancellationToken token = default)
    {
      var acs = new AwaitableCompletionSource();
      workQueue.AddLast(new QueuedWork(work, acs, token));
      return acs.Awaitable;
    }

    private async Awaitable PerformWork(QueuedWork queuedWork)
    {
      if (IsWorking)
      {
        Debug.LogError($"Unable to work {queuedWork.work.Name} because worker is already working {currentWork?.work?.Name}");
        return;
      }

      currentWork = queuedWork;
      currentWorkTokenSource = new();
      var linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(
        currentWorkTokenSource.Token,
        queuedWork.token,
        Application.exitCancellationToken
      );

      try
      {
        if (!linkedTokenSource.IsCancellationRequested)
        {
          await WalkTo(queuedWork.work.Position, linkedTokenSource.Token);
        }

        if (!linkedTokenSource.IsCancellationRequested)
        {
          await queuedWork.work.ExecuteAsync(this, linkedTokenSource.Token);
        }
      }
      catch (OperationCanceledException)
      {
        // ignore
      }
      finally
      {
        currentWorkTokenSource.Dispose();
        linkedTokenSource.Dispose();
        queuedWork.acs.SetResult();
        currentWork = null;
      }
    }

    public void CancelCurrentWork()
    {
      if (currentWorkTokenSource != null && !currentWorkTokenSource.IsCancellationRequested)
      {
        currentWorkTokenSource.Cancel();
      }
    }

    public async Awaitable WalkTo(Vector3 destination, CancellationToken token)
    {
      agent.speed = Game.TechTree.WorkerMoveSpeed.FloatValue;

      agent.SetDestination(destination);

      while (agent.pathPending && !token.IsCancellationRequested)
        await Awaitable.NextFrameAsync(token);

      if (agent.pathStatus != NavMeshPathStatus.PathComplete)
      {
        return;
      }

      while (
        (agent.remainingDistance > agent.stoppingDistance || agent.velocity.magnitude > 0f)
        && !token.IsCancellationRequested)
        await Awaitable.NextFrameAsync(token);
    }

    public void GoToSleep()
    {
      workQueue.Clear();

      if (IsWorking)
      {
        CancelCurrentWork();
      }

      if (ResourceInventory.ContainsResources)
      {
        _ = QueueWork(new DepositResources());
      }

      _ = QueueWork(new Sleep());
    }
  }
}
