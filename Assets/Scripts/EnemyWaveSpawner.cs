using UnityEngine;

public class EnemyWaveSpawner : MonoBehaviour
{
    [SerializeField]private Transform[] enemySpawns;
    [SerializeField]private GameObject enemyPrefab;

    [SerializeField]private float timeBetweenWaves;
    [SerializeField]private int firstWaveNumbers;
    [SerializeField]private int maxSpawnedEnemys = 20;
    public int waveNumbers;
    private int spawnedEnemys;
    [SerializeField]private float waveMulitplier;
    public float nextWaveTime;

    public bool spawningEnemys;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextWaveTime = timeBetweenWaves;
        waveNumbers = firstWaveNumbers;
    }

    // Update is called once per frame
    void Update()
    {
        if(nextWaveTime > 0)
        {
            nextWaveTime -= Time.deltaTime;
            if(nextWaveTime <= 0)
            {
                nextWaveTime = timeBetweenWaves;
                spawningEnemys = true;
            }
        }

        if (spawningEnemys && spawnedEnemys < maxSpawnedEnemys)
        {
            SpawnEnemys();
        }
    }


    

    void SpawnEnemys()
    {
        
        for (int i = 0; i < waveNumbers; i++)
        {
            spawnedEnemys++;
            SpawnSingleEnemy();
            Debug.Log(i);
            

        }
    }

    void SpawnSingleEnemy()
    {
        int randomPos = Random.Range(0 , enemySpawns.Length);
        Instantiate(enemyPrefab, enemySpawns[randomPos].position, enemyPrefab.transform.rotation);

    }


}
