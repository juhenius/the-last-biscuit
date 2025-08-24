using System;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace Project
{
  public class GameUi : MonoBehaviour
  {
    [SerializeField]
    private DayUi dayUi;
    [SerializeField]
    private NightUi nightUi;
    [SerializeField]
    private TextMeshProUGUI stockpile;

    public Action OnNightEnd { get; internal set; }

    public void Init()
    {
      gameObject.SetActive(false);
      dayUi.Init();
      nightUi.Init();
      nightUi.OnContinue += StartNextDay;
    }

    public Awaitable Activate()
    {
      gameObject.SetActive(true);
      Game.Run.Stockpile.OnAmountChanged += UpdateStockpile;
      UpdateStockpile();
      return AwaitableUtils.CompletedAwaitable;
    }

    public Awaitable Deactivate()
    {
      gameObject.SetActive(false);
      Game.Run.Stockpile.OnAmountChanged -= UpdateStockpile;
      return AwaitableUtils.CompletedAwaitable;
    }

    public async Awaitable ActivateDayUi()
    {
      await dayUi.Activate();
    }

    public async Awaitable DeactivateDayUi()
    {
      await dayUi.Deactivate();
    }

    public async Awaitable ActivateNightUi()
    {
      await nightUi.Activate();
    }

    public async Awaitable DeactivateNightUi()
    {
      await nightUi.Deactivate();
    }

    public void StartNextDay()
    {
      OnNightEnd?.Invoke();
    }

    private void UpdateStockpile(ResourceType type, int amount)
    {
      UpdateStockpile();
    }

    private void UpdateStockpile()
    {
      stockpile.text = string.Join(
        "   ",
        Game.Run.Stockpile.Types.Select(type => $"{type}: {Game.Run.Stockpile.GetAmount(type)}"));
    }
  }
}
