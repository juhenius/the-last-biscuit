using PrimeTween;
using UnityEngine;

namespace Project
{
  [RequireComponent(typeof(CanvasGroup))]
  public class EndUi : MonoBehaviour
  {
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
      await Tween.Alpha(canvasGroup, endValue: 1f, duration: 1.5f);
    }

    public async Awaitable Deactivate()
    {
      await Tween.Alpha(canvasGroup, endValue: 0f, duration: 1.5f);
      gameObject.SetActive(false);
    }
  }
}
