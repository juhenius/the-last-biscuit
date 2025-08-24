using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project
{
  public class Run : MonoBehaviour
  {
    [SerializeField]
    private Player player;

    public event Action OnDayEnd;
    public event Action OnGameEnd;

    public int DayNumber { get; private set; }
    public ResourceInventory Stockpile { get; private set; } = new();
    public TechTree TechTree { get; private set; } = new();
    public Player Player => player;

    private bool running = false;

    public void Init()
    {
      DayNumber = 1;
      player.gameObject.SetActive(false);
      Game.ResourceManager.RespawnNodes();
      Stockpile.Reset();
      // Stockpile.Add(ResourceType.Wood, 1000000);
      // Stockpile.Add(ResourceType.Stone, 1000000);
      // Stockpile.Add(ResourceType.Gold, 1000000);
    }

    public Awaitable Activate()
    {
      Game.Music.StartFromBeginning();
      return AwaitableUtils.CompletedAwaitable;
    }

    public Awaitable Deactivate()
    {
      return AwaitableUtils.CompletedAwaitable;
    }

    public void StartDay()
    {
      DayNumber += 1;
      Game.ResourceManager.RespawnNodes();
      Game.TimeOfDay.SetTimeToSunrise();
      player.gameObject.SetActive(true);
      running = true;
    }

    public void EndDay()
    {
      running = false;
      player.gameObject.SetActive(false);
      Game.WorkerManager.GoToSleep();
      Game.ResourceManager.DespawnUncollectedResources();
      OnDayEnd?.Invoke();
    }

    public void EndGame()
    {
      OnGameEnd?.Invoke();
    }

    private void Update()
    {
      if (!running)
      {
        return;
      }

      Game.TimeOfDay.TickTime(Time.deltaTime);

      if (Game.TimeOfDay.IsNight)
      {
        EndDay();
      }
    }
  }
}
