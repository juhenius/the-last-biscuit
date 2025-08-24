using System;
using UnityEngine;

namespace Project
{
  public class Campsite : MonoBehaviour
  {
    [SerializeField]
    private GameObject workerPrefab;
    [SerializeField]
    private Transform sleepPoint;
    [SerializeField]
    private Transform dropOffPoint;

    public Vector3 SleepPoint => sleepPoint.position;
    public Vector3 DropOffPoint => dropOffPoint.position;

    public void SpawnWorker()
    {
      Instantiate(workerPrefab, SleepPoint, Quaternion.identity);
    }

    private void Start()
    {
      for (int i = 0; i < 3; i++)
      {
        SpawnWorker();
      }
    }
  }
}
