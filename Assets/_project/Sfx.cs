using UnityEngine;

namespace Project
{
  public class Sfx : MonoBehaviour
  {
    [SerializeField]
    private AudioClip toolSfx;

    public void PlayToolSfx()
    {
      AudioSource.PlayClipAtPoint(toolSfx, transform.position);
    }
  }
}
