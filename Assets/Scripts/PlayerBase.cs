using System;
using UnityEngine;

public class PlayerBase : MonoBehaviour
{
    [SerializeField]private float levelUpXPMultiplier;
    public int nextLevelXP;
    public int actualXP;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable() => EnemyBaseStats.OnEnemyKilled += GainXP;

    void OnDisable() => EnemyBaseStats.OnEnemyKilled -= GainXP;




    public void GainXP(int Experience)
    {
        Debug.Log(Experience);
        actualXP += Experience;

        if(actualXP == nextLevelXP)
        {
            LevelUp();
        }
    }


    private void LevelUp()
    {
        float newXP = nextLevelXP * levelUpXPMultiplier;
        nextLevelXP = (int)newXP;
        actualXP = 0;
        
    }
}
