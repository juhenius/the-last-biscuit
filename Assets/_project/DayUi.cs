using PrimeTween;
using TMPro;
using UnityEngine;

namespace Project
{
  [RequireComponent(typeof(CanvasGroup))]
  public class DayUi : MonoBehaviour
  {
    [SerializeField]
    private TextMeshProUGUI dayNumber;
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

      if (Game.Run.DayNumber > 1)
      {
        dayNumber.text = $"Day {Game.Run.DayNumber}";
      }

      await Tween.Alpha(canvasGroup, endValue: 1f, duration: 0.5f);
    }

    public async Awaitable Deactivate()
    {
      await Tween.Alpha(canvasGroup, endValue: 0f, duration: 0.5f);
      gameObject.SetActive(false);
    }
  }
}
