using UnityEngine;
using System.Collections.Generic;

public class PairSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject packagePrefab;
    public GameObject customerPrefab;
    public GameObject speedBoostPrefab;

    [Header("Spawn points (place these on road)")]
    public Transform[] spawnPoints;

    [Header("Options")]
    public float minDistanceBetweenPair = 2f;

    [Range(0f, 1f)]
    public float speedBoostChance = 0.1f;

    // call to spawn one pair
    public void SpawnPair()
    {
        if (spawnPoints == null || spawnPoints.Length < 2)
        {
            Debug.LogWarning("Need at least 2 spawn points assigned.");
            return;
        }

        
        int idxA = Random.Range(0, spawnPoints.Length);

        
        int attempts = 0;
        int idxB = idxA;
        while (attempts < 10)
        {
            idxB = Random.Range(0, spawnPoints.Length);
            if (idxB == idxA) { attempts++; continue; }
            float dist = Vector2.Distance(spawnPoints[idxA].position, spawnPoints[idxB].position);
            if (dist >= minDistanceBetweenPair) break;
            attempts++;
        }

        // fallback: if still same choose next index
        if (idxB == idxA) idxB = (idxA + 1) % spawnPoints.Length;

        Instantiate(packagePrefab, spawnPoints[idxA].position, Quaternion.identity);
        Instantiate(customerPrefab, spawnPoints[idxB].position, Quaternion.identity);

        TrySpawnSpeedBoost(idxA, idxB);
    }

    // optional: spawn repeatedly every n seconds
    public void StartAutoSpawn(float everySeconds)
    {
        InvokeRepeating(nameof(SpawnPair), 0.5f, everySeconds);
    }

    public void StopAutoSpawn()
    {
        CancelInvoke(nameof(SpawnPair));

    }

    private void TrySpawnSpeedBoost(int usedA, int usedB)
    {
        if (speedBoostPrefab == null) return;

        // roll chance
        if (Random.value > speedBoostChance)
            return; // skip most of the time

        // choose a point NOT equal to package or customer spawn point
        int idx = usedA;
        int attempts = 0;

        while ((idx == usedA || idx == usedB) && attempts < 10)
        {
            idx = Random.Range(0, spawnPoints.Length);
            attempts++;
        }

        Instantiate(speedBoostPrefab, spawnPoints[idx].position, Quaternion.identity);
    }

}
