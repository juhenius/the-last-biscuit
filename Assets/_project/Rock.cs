using PrimeTween;
using UnityEngine;

namespace Project
{
  public class Rock : Node
  {
    override protected void DoToolAnimation()
    {
      Tween.ShakeLocalPosition(transform, strength: new Vector3(0.02f, 0.1f, 0.02f), duration: 0.3f, frequency: 2);
    }
  }
}
