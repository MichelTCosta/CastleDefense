using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Runtime.CompilerServices;
public class EnemyWaveSpawner : MonoBehaviour
{
    [SerializeField]private Transform[] enemySpawns;
    
    [SerializeField]private GameObject enemyPrefab;


    private bool isSpawning;
    private bool blockSpawns;

    [SerializeField]private int enemyWaveNumbers;

    [SerializeField]private float timeBetweenWaves;
    [SerializeField]private float nextWaveMultiplayer;

    [SerializeField]private int numberOfEnemysSpawned;
    [SerializeField]private int spawnedEnemysLimit;
    public float timeBetweenWavesCounter;




    

    [SerializeField]private Transform objectiveTransform;

    public Transform closestTarget;

    private List<Transform> aliveEnemys = new List<Transform>{}; 
    private float enemyDistaceObjective;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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




    }




    private void SpawnEnemy()
    {
        for (int i = 0; i < enemyWaveNumbers; i++)
        {
            Debug.Log(i);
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
    

    void FixedUpdate()
    {
        FindClosestTarget();
        if(isSpawning && numberOfEnemysSpawned == enemyWaveNumbers && aliveEnemys.Count <= 0)
        {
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



    void FindClosestTarget()
    {
        if(aliveEnemys.Count > 0) {
            for (int i = 0; i < aliveEnemys.Count ; i++)
            {
                Transform enemyTransfrom =  aliveEnemys[i];
                float distance  = (enemyTransfrom.position - objectiveTransform.position).sqrMagnitude;
                if(i == 0) //Gets the first enemy on the list and set it as the closest to the player
                {
                    enemyDistaceObjective = distance; 
                    closestTarget = aliveEnemys[i];
                }
                else if(distance < enemyDistaceObjective * enemyDistaceObjective)//Check last closest and next in list to find new closest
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
