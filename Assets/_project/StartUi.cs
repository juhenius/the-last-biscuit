using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project
{
  [RequireComponent(typeof(CanvasGroup))]
  public class StartUi : MonoBehaviour
  {
    public event Action OnContinue;
    private CanvasGroup canvasGroup;

    public void Init()
    {
      gameObject.SetActive(false);
      canvasGroup = GetComponent<CanvasGroup>();
      canvasGroup.alpha = 0f;
    }

    public async Awaitable Activate()
    {
      gameObject.SetActive(true);
      await Tween.Alpha(canvasGroup, endValue: 1f, duration: 0.5f);
    }

    public async Awaitable Deactivate()
    {
      await Tween.Alpha(canvasGroup, endValue: 0f, duration: 0.5f);
      gameObject.SetActive(false);
    }

    private void Update()
    {
      if (Keyboard.current.anyKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
      {
        OnContinue?.Invoke();
      }
    }
  }
}
