using UnityEngine;
using System;
using System.Collections;
public class EnemyBaseStats : MonoBehaviour, IDamageable
{
    [SerializeField]private int health;

    public EnemyWaveSpawner waveSpawner;
    public int enemyXPDrop;
    public static event Action<int> OnEnemyKilled;

    private Coroutine poisonCoroutine;
    private Coroutine bleedCoroutine;
    private Coroutine onFireCoroutine;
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

    public void ApplyEfffects(BulletEffects bulletEffect, float chanceToHit, int EffectDamage, float EffectDuration, float effectDamageCooldown)
    {
        if(bulletEffect == BulletEffects.Normal) return;

        float randChance = UnityEngine.Random.Range(chanceToHit, 100);

        if(randChance <= chanceToHit)
        {
            switch (bulletEffect)
            {
                case BulletEffects.Poison:
                    if(poisonCoroutine != null) StartCoroutine(PoisonEffect(EffectDamage, EffectDuration, effectDamageCooldown));
                break;

                case BulletEffects.Bleed:
                    if(bleedCoroutine != null) StartCoroutine(BleedEffect(EffectDamage, EffectDuration, effectDamageCooldown));
                break;

                case BulletEffects.Incendiary:
                    if(onFireCoroutine != null) StartCoroutine(OnFireEffect(EffectDamage, EffectDuration, effectDamageCooldown));
                break;
            }
        }
    }

    private IEnumerator PoisonEffect(int damage, float PoisonDuration, float DamageCooldown)
    {
        float effectTimeCounter = 0f;

        while(effectTimeCounter < PoisonDuration)
        {
            health -= damage;


            yield return new WaitForSeconds(DamageCooldown);

            effectTimeCounter += 1f;
        }

        poisonCoroutine = null;
    }


    private IEnumerator BleedEffect(int damage, float BleedDuration, float DamageCooldown)
    {
        float effectTimeCounter = 0f;

        while(effectTimeCounter < BleedDuration)
        {
            health -= damage;


            yield return new WaitForSeconds(DamageCooldown);

            effectTimeCounter += 1f;
        }

        bleedCoroutine = null;
    }

    private IEnumerator OnFireEffect(int damage, float OnFireDuration, float DamageCooldown)
    {
        float effectTimeCounter = 0f;

        while(effectTimeCounter < OnFireDuration)
        {
            health -= damage;


            yield return new WaitForSeconds(DamageCooldown);

            effectTimeCounter += 1f;
        }

        onFireCoroutine = null;
    }


}
