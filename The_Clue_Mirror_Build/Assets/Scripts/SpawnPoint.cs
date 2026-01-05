using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public static List<SpawnPoint> allSpawnPoints = new List<SpawnPoint>();

    private void Awake()
    {
        allSpawnPoints.Add(this);
    }
    private void OnDestroy()
    {
        allSpawnPoints.Remove(this);
    }
}
