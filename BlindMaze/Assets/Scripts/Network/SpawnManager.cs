using UnityEngine;
using Mirror;
using System.Collections.Generic;

public class SpawnManager : NetworkBehaviour
{
    public static SpawnManager instance;
    public List<Transform> spawnPoints = new List<Transform>();

    void Awake()
    {
        instance = this;
    }

    public Transform GetSpawnPoint(int index)
    {
        return spawnPoints[index % spawnPoints.Count];
    }


}