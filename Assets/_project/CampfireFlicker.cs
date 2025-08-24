using UnityEngine;

namespace Project
{
  [RequireComponent(typeof(Light))]
  public class CampfireFlicker : MonoBehaviour
  {
    [Header("Intensity Settings")]
    [SerializeField]
    private float baseIntensity = 2f;
    [SerializeField]
    private float intensityVariation = 0.5f;
    [SerializeField]
    private float intensitySpeed = 10f;

    [Header("Range Settings")]
    [SerializeField]
    private float baseRange = 5f;
    [SerializeField]
    private float rangeVariation = 0.3f;
    [SerializeField]
    private float rangeSpeed = 5f;

    [Header("Flicker Smoothness")]
    [SerializeField]
    private float noiseSpeed = 1f;

    private Light pointLight;
    private float seed;

    void Start()
    {
      pointLight = GetComponent<Light>();
      seed = Random.Range(0f, 100f);
    }

    void Update()
    {
      float time = Time.time * noiseSpeed + seed;
      float intensityNoise = Mathf.PerlinNoise(time * intensitySpeed, 0f);
      float rangeNoise = Mathf.PerlinNoise(time * rangeSpeed, 100f);
      pointLight.intensity = baseIntensity + (intensityNoise - 0.5f) * intensityVariation * 2f;
      pointLight.range = baseRange + (rangeNoise - 0.5f) * rangeVariation * 2f;
    }
  }

}
