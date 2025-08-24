using UnityEngine;
using UnityEngine.InputSystem;

namespace Project
{
  public class TimeOfDay : MonoBehaviour
  {
    [SerializeField]
    private Light sun;
    private float currentTime = 0.0f;

    public float CurrentTime
    {
      get => Mathf.Clamp(currentTime, sunriseAt, sunsetAt);
      set
      {
        currentTime = value;
        UpdateLighting();
      }
    }
    public bool IsNight => !IsDay;
    public bool IsDay => currentTime >= sunriseAt && currentTime <= sunsetAt;

    private float DayDurationInSeconds => Game.TechTree.DayDuration.FloatValue;
    private readonly float sunriseAt = 6f;
    private readonly float sunsetAt = 24f;
    private readonly float daylightFadeInDuration = 1f;
    private readonly float daylightFadeOutDuration = 4f;

    private void Start()
    {
      CurrentTime = 0f;
    }

    public void SetTimeToSunrise()
    {
      CurrentTime = sunriseAt;
    }

    public void TickTime(float deltaTime)
    {
      var timeScale = (sunsetAt - sunriseAt) / DayDurationInSeconds;
      var elapsedTime = deltaTime * timeScale;
      CurrentTime += elapsedTime;
    }

    private void UpdateLighting()
    {
      RenderSettings.ambientLight = GetAmbientColor(CurrentTime);

      sun.transform.rotation = GetSunlightDirection(CurrentTime);
      sun.color = GetSunColor(CurrentTime);
    }

    private Color GetAmbientColor(float time)
    {
      return GetLightColor(time, Color.black, Color.gray3);
    }
    private Color GetSunColor(float time)
    {
      return GetLightColor(time, Color.black, Color.white);
    }

    private Color GetLightColor(float time, Color nightColor, Color dayColor)
    {
      var morningTransitionStart = sunriseAt;
      var morningTransitionEnd = sunriseAt + daylightFadeInDuration;
      var nightTransitionStart = sunsetAt - daylightFadeOutDuration;
      var nightTransitionEnd = sunsetAt;

      time = Mathf.Repeat(time, 24f);

      if (time < morningTransitionStart)
      {
        return nightColor;
      }
      else if (time < morningTransitionEnd)
      {
        float t = Mathf.InverseLerp(morningTransitionStart, morningTransitionEnd, time);
        return Color.Lerp(nightColor, dayColor, t);
      }
      else if (time < nightTransitionStart)
      {
        return dayColor;
      }
      else if (time < nightTransitionEnd)
      {
        float t = Mathf.InverseLerp(nightTransitionStart, nightTransitionEnd, time);
        return Color.Lerp(dayColor, nightColor, t);
      }

      return nightColor;
    }

    private Quaternion GetSunlightDirection(float time)
    {
      var startRotation = Quaternion.Euler(40f, 160f, 0f);
      var midRotation = Quaternion.Euler(70f, 225f, 0f);
      var endRotation = Quaternion.Euler(40f, 310f, 0f);
      var midday = 12f;

      time = Mathf.Repeat(time, 24f);

      if (time < sunriseAt)
      {
        return startRotation;
      }
      else if (time < midday)
      {
        var t = Mathf.InverseLerp(sunriseAt, midday, time);
        return Quaternion.Slerp(startRotation, midRotation, t);
      }
      else if (time < sunsetAt)
      {
        var t = Mathf.InverseLerp(midday, sunsetAt, time);
        return Quaternion.Slerp(midRotation, endRotation, t);
      }

      return endRotation;
    }
  }
}
