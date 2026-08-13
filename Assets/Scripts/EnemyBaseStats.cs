using UnityEngine;
using System;
public class EnemyBaseStats : MonoBehaviour, IDamageable
{
    [SerializeField]private int health;

    public EnemyWaveSpawner waveSpawner;
    public int enemyXPDrop;
    public static event Action<int> OnEnemyKilled;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Taken Damage, Actual Health: " + health);
        if(health <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        waveSpawner.RemoveFromList(transform);
        OnEnemyKilled?.Invoke(enemyXPDrop);
        Destroy(this.gameObject);
    }
}
