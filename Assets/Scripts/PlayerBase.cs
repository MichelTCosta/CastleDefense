using System;
using UnityEngine;

public class PlayerBase : MonoBehaviour
{
    [SerializeField]private float levelUpXPMultiplier;
    public int nextLevelXP;
    public int actualXP;
    public int lvl;
    public static event Action onLevelUp;
    public int playerMoney;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        EnemyBaseStats.OnEnemyKilled += EnemyDeathRewards;
        EnemyBaseStats.OnMonsterDropMoney += AddMoney;
    }

    void OnDisable()
    {
        EnemyBaseStats.OnEnemyKilled -= EnemyDeathRewards;
        EnemyBaseStats.OnMonsterDropMoney -= AddMoney;
    } 




    public void EnemyDeathRewards(int Experience)
    {

        actualXP += Experience;

        if(actualXP >= nextLevelXP)
        {
            LevelUp();
        }
    }

    public void AddMoney(int value)
    {
        playerMoney += value;
    }

    public void RemoveMoney(int value)
    {
        playerMoney -= value;
    }


    private void LevelUp()
    {
        lvl++;
        onLevelUp?.Invoke();
        float newXP = nextLevelXP * levelUpXPMultiplier;
        nextLevelXP = (int)newXP;
        actualXP = 0;
        
    }
}
