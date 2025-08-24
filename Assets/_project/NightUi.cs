using System;
using PrimeTween;
using UnityEngine;

namespace Project
{
  [RequireComponent(typeof(CanvasGroup))]
  public class NightUi : MonoBehaviour
  {
    public event Action OnContinue;

    private ShopUi shopUi;
    private CanvasGroup canvasGroup;

    public void Init()
    {
      gameObject.SetActive(false);
      canvasGroup = GetComponent<CanvasGroup>();
      canvasGroup.alpha = 0f;
      shopUi = GetComponentInChildren<ShopUi>();

      Game.TechTree.OnTechTreeUpdate += () => shopUi.UpdateShopItems();
    }

    public async Awaitable Activate()
    {
      shopUi.UpdateShopItems();
      gameObject.SetActive(true);
      await Tween.Alpha(canvasGroup, endValue: 1f, duration: 0.5f);
    }

    public async Awaitable Deactivate()
    {
      await Tween.Alpha(canvasGroup, endValue: 0f, duration: 0.5f);
      gameObject.SetActive(false);
    }

    public void StartNextDay()
    {
      OnContinue?.Invoke();
    }
  }
}
