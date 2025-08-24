using PrimeTween;
using UnityEngine;

namespace Project
{
  [RequireComponent(typeof(AudioSource))]
  public class Music : MonoBehaviour
  {
    private AudioSource audioSource;
    private readonly float fadeDuration = 2.0f;

    private void Awake()
    {
      audioSource = GetComponent<AudioSource>();
      audioSource.playOnAwake = false;
      audioSource.loop = true;
    }

    public void StartFromBeginning()
    {
      audioSource.Stop();
      audioSource.time = 0f;
      audioSource.volume = 1f;
      audioSource.Play();
    }

    public async void FadeOutAndStop()
    {
      await Tween.AudioVolume(audioSource, endValue: 0f, duration: fadeDuration);
      audioSource.volume = 0f;
      audioSource.Stop();
    }
  }
}
