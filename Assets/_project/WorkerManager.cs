using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Project
{
  public class WorkerManager : MonoBehaviour
  {
    private readonly List<IWork> pendingWork = new();
    private readonly HashSet<Worker> workers = new();
    private readonly HashSet<Worker> idleWorkers = new();

    private readonly float idleWorkerCheckDelay = 0.1f;
    private float secondsUntilNextIdleWorkerCheck = 0f;

    private void Update()
    {
      CheckIdleWorkers(Time.deltaTime);
    }

    public void RegisterWorker(Worker worker)
    {
      workers.Add(worker);
    }

    public void UnregisterWorker(Worker worker)
    {
      workers.Remove(worker);
    }

    public void RegisterIdleWorker(Worker worker)
    {
      idleWorkers.Add(worker);
    }

    public void UnregisterIdleWorker(Worker worker)
    {
      idleWorkers.Remove(worker);
    }

    public void RegisterWork(IWork work)
    {
      pendingWork.Add(work);
    }

    public void UnregisterWork(IWork work)
    {
      pendingWork.Remove(work);
    }

    public void GoToSleep()
    {
      foreach (var worker in workers)
      {
        worker.GoToSleep();
      }
    }

    private void CheckIdleWorkers(float deltaTime)
    {
      secondsUntilNextIdleWorkerCheck -= deltaTime;
      if (secondsUntilNextIdleWorkerCheck > 0f)
      {
        return;
      }

      secondsUntilNextIdleWorkerCheck = idleWorkerCheckDelay;

      while (pendingWork.Count > 0 && idleWorkers.Count > 0)
      {
        var work = pendingWork.FirstOrDefault();
        var worker = idleWorkers.FirstOrDefault();

        pendingWork.Remove(work);
        idleWorkers.Remove(worker);

        PerformWork(worker, work);
      }
    }

    public async void PerformWork(Worker worker, IWork work)
    {
      try
      {
        await worker.QueueWork(work);
      }
      catch (OperationCanceledException)
      {
        // ignore
      }

      if (!work.IsDone)
      {
        RegisterWork(work);
      }
    }
  }
}
