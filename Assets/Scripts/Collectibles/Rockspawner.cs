using System.Collections;
using UnityEngine;

public class Rockspawner : MonoBehaviour
{
    public GameObject RockPrefab;
    public Transform RockSpawnPos;

    public IEnumerator SpawnRock() 
    {
        yield return new WaitForSeconds(5f);
        Instantiate(RockPrefab, RockSpawnPos);
    }
}
