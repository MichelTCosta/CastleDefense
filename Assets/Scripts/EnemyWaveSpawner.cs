using System.Collections.Generic;
using UnityEngine;


public class EnemyWaveSpawner : MonoBehaviour
{
    [SerializeField]private Transform[] enemySpawns;
    
    [SerializeField]private GameObject enemyPrefab;
    [SerializeField]private GameObject bossPrefab;


    private bool isSpawning;
    private bool blockSpawns;



    [SerializeField]private int enemyWaveNumbers;

    [SerializeField]private float timeBetweenWaves;
    [SerializeField]private float nextWaveMultiplayer;

    [SerializeField]private int numberOfEnemysSpawned;
    [SerializeField]private int spawnedEnemysLimit;
    public static float timeBetweenWavesCounter;

    public int waveNumber = 1;

    public bool bossWave;


    [SerializeField]private Transform objectiveTransform;

    public Transform closestTarget;

    public List<Transform> aliveEnemys = new List<Transform>{}; 
    private float enemyDistaceObjective;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        timeBetweenWavesCounter = timeBetweenWaves;
    }

    // Update is called once per frame
    void Update()
    {


        if(isSpawning == false && timeBetweenWavesCounter > 0)
        {
            timeBetweenWavesCounter -= Time.deltaTime;
            if(timeBetweenWavesCounter <= 0)
            {
                isSpawning = true;
                SpawnEnemy();
            }
        }

        FindClosestTarget();

        if(isSpawning && numberOfEnemysSpawned == enemyWaveNumbers && aliveEnemys.Count <= 0 ) //Wave Manager
        {
            Debug.Log("manager working");
            waveNumber ++;

            if(waveNumber == 2)
            {
                bossWave = true;

            } 
            


            float nextWaveNumbers = enemyWaveNumbers * nextWaveMultiplayer;
            enemyWaveNumbers = (int)nextWaveNumbers;
            numberOfEnemysSpawned = 0;
            isSpawning = false;
            timeBetweenWavesCounter = timeBetweenWaves;
        }

        if(blockSpawns && aliveEnemys.Count < spawnedEnemysLimit)
        {
            blockSpawns = false;
            SpawnEnemy();
        }
                



    }




    private void SpawnEnemy()
    {
        if (bossWave)
        {

                int rNum = Random.Range(0, enemySpawns.Length);
                GameObject boss = Instantiate(bossPrefab, enemySpawns[rNum].position, bossPrefab.transform.rotation);
                boss.GetComponent<EnemyObjectiveAttack>().gateObjective = objectiveTransform;
                boss.GetComponent<EnemyBaseStats>().waveSpawner = this;
                aliveEnemys.Add(boss.transform);
                bossWave = false;
                numberOfEnemysSpawned = enemyWaveNumbers;
        }
        else
        {
            for (int i = 0; i < enemyWaveNumbers; i++)
            {
                if(aliveEnemys.Count >= spawnedEnemysLimit) blockSpawns = true;
                if(blockSpawns) return;
                numberOfEnemysSpawned++;
                int RanNum = Random.Range(0, enemySpawns.Length);
                GameObject enemy = Instantiate(enemyPrefab, enemySpawns[RanNum].position, enemyPrefab.transform.rotation);
                aliveEnemys.Add(enemy.transform);
                enemy.GetComponent<EnemyObjectiveAttack>().gateObjective = objectiveTransform;
                enemy.GetComponent<EnemyBaseStats>().waveSpawner = this;
                 
            }
            
        }


    }
    





    void FindClosestTarget()
    {
        if(aliveEnemys.Count > 0) {
            for (int i = 0; i < aliveEnemys.Count ; i++)
            {
                Transform enemyTransfrom =  aliveEnemys[i];
                float distance  = (objectiveTransform.position - enemyTransfrom.position).sqrMagnitude;
                if(i == 0) //Gets the first enemy on the list and set it as the closest to the player
                {
                    enemyDistaceObjective = distance; 
                    closestTarget = aliveEnemys[i];
                }
                else if(distance < enemyDistaceObjective)//Check last closest and next in list to find new closest
                {                                                           
                    enemyDistaceObjective = distance; 
                    closestTarget = aliveEnemys[i];
                }
            }

        }
    }

    public void RemoveFromList(Transform enemy)
    {
        aliveEnemys.Remove(enemy);
    }


}
