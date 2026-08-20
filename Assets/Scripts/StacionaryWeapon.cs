using Unity.VisualScripting;
using UnityEngine;

public enum BulletEffects{Poison, Bleed, Incendiary, Normal}
public class StacionaryWeapon : MonoBehaviour
{
    [Header("Stats")]
    public int damage;
    public float rateOfFire;
    private float nextFireTime;
    public ItemToUpgrade itemType;

    [Header("Bullet Effects Config")]
    public BulletEffects effectsOnBullet;
    public float chanceToHit;
    public int effectDamage;
    public float effectDuration;
    public float effectDamageCooldown;


    [Header("References")]
    public Transform target;
    [SerializeField]private Transform weaponHolder;
    private EnemyWaveSpawner waveSpawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveSpawner = FindFirstObjectByType<EnemyWaveSpawner>();

    }

    /// <summary>
    /// This function is called when the object becomes enabled and active.
    /// </summary>
    void OnEnable()
    {
        UpgradeManager.Instance.AddWeapon(itemType, gameObject);
    }

    void OnDisable()
    {
        UpgradeManager.Instance.RemoveWeapon(itemType, gameObject);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        AttackTarget();

        if(waveSpawner.closestTarget != null)
        {
            target = waveSpawner.closestTarget;
        }
    }

    void AttackTarget()
    {
        if(target == null) return;
        if(Time.time >= nextFireTime)
        {
            weaponHolder.LookAt(target);
            Shoot();
            nextFireTime = Time.time + rateOfFire;       
        }
        
    }

    void Shoot()
    {
        EnemyBaseStats enemy = target.GetComponent<EnemyBaseStats>();
        enemy.TakeDamage(damage);
        enemy.ApplyEfffects(effectsOnBullet,chanceToHit, effectDamage, effectDuration, effectDamageCooldown);
    }

}
