using System.Collections;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{

    public GameObject enemyPrefab;
    public Transform spawnPoint;

    public float spawnMinTime;
    public float spawnMaxTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }


    void Spawn()
    {
        
        Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(spawnMinTime, spawnMaxTime);
            yield return new WaitForSeconds(waitTime);
            Spawn();
        }
    }
}
