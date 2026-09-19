using UnityEngine;
using System;
using System.Collections;
public class EnemyBaseStats : MonoBehaviour, IDamageable
{
    [SerializeField]private int health;

    public EnemyWaveSpawner waveSpawner;
    public int enemyXPDrop;
    public int monsterDropMoney;

    public static event Action<int> OnEnemyKilled;
    public static event Action<int> OnMonsterDropMoney;


    private Coroutine poisonCoroutine;
    private Coroutine bleedCoroutine;
    private Coroutine onFireCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        monsterDropMoney =  UnityEngine.Random.Range(monsterDropMoney, monsterDropMoney + 10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage, Transform attacker)
    {
        health -= damage;


        if(health <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        waveSpawner.RemoveFromList(transform);
        OnEnemyKilled?.Invoke(enemyXPDrop);
        OnMonsterDropMoney?.Invoke(monsterDropMoney);
        Destroy(this.gameObject);
    }

    public void ApplyEfffects(BulletEffects bulletEffect, float chanceToHit, int EffectDamage, float EffectDuration, float effectDamageCooldown)
    {
        if(bulletEffect == BulletEffects.Normal) return;

        float randChance = UnityEngine.Random.Range(chanceToHit, 100);

        if(randChance <= chanceToHit)
        {

            if(bulletEffect.HasFlag(BulletEffects.Poison))
            {
                    if(poisonCoroutine == null) StartCoroutine(PoisonEffect(EffectDamage, EffectDuration, effectDamageCooldown));
                    Debug.Log("Poisoned");
            }
            if(bulletEffect.HasFlag(BulletEffects.Bleed))
            {
                    if(bleedCoroutine == null) StartCoroutine(BleedEffect(EffectDamage, EffectDuration, effectDamageCooldown));
                    Debug.Log("Bleeding");
            }
            if(bulletEffect.HasFlag(BulletEffects.Incendiary))
            {
                    if(onFireCoroutine == null) StartCoroutine(OnFireEffect(EffectDamage, EffectDuration, effectDamageCooldown));
                    Debug.Log("OnFire");
            }


        }
    }

    private IEnumerator PoisonEffect(int damage, float PoisonDuration, float DamageCooldown)
    {
        float effectTimeCounter = 0f;

        while(effectTimeCounter < PoisonDuration)
        {
            health -= damage;

            Debug.Log("Poison Damage " + damage);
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

        Debug.Log("Bleed Damage " + damage);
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

            Debug.Log("Fire Damage " + damage);
            yield return new WaitForSeconds(DamageCooldown);

            effectTimeCounter += 1f;
        }

        onFireCoroutine = null;
    }


}
