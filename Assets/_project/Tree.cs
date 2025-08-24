using PrimeTween;
using UnityEngine;

namespace Project
{
  public class Tree : Node
  {
    override protected async Awaitable DoBreakAnimation()
    {
      await Tween.LocalRotation(transform, endValue: new Vector3(90f, 0f, 0f), duration: 1f, ease: Ease.InSine);
      await base.DoBreakAnimation();
    }

    override protected async Awaitable DoSpawnAnimation()
    {
      await Tween.Scale(transform, startValue: Vector3.zero, endValue: new Vector3(1, 1f, 1f), duration: 1f, ease: Ease.OutSine);
    }
  }
}
