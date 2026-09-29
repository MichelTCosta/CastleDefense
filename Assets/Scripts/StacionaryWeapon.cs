using Unity.VisualScripting;
using UnityEngine;

[System.Flags]
public enum BulletEffects{
    Normal = 0,
    Poison = 1 << 0,
    Bleed = 1 << 1, 
    Incendiary = 1 << 2
    
    }
public class StacionaryWeapon : MonoBehaviour
{
    [Header("Stats")]
    public int damage;
    public float rateOfFire;
    private float nextFireTime;
    public ItemToUpgrade itemType;

    [Header("Bullet Effects Config")]
    public BulletEffects effectsOnBullet;
    public float chanceToHit = 5;
    public int effectDamage = 2;
    public float effectDuration = 2;
    public float effectDamageCooldown = 4;

    [Header("Effects")]
    [SerializeField] private AudioClip gunSound;


    [Header("References")]
    public Transform target;
    [SerializeField]private Transform weaponHolder;
    private EnemyWaveSpawner waveSpawner;
    private AudioSource audioSource;

    void Start()
    {
        waveSpawner = FindFirstObjectByType<EnemyWaveSpawner>();
        audioSource = GetComponent<AudioSource>();

    }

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
        audioSource.pitch = Random.Range(0.8f, 1.1f);
        audioSource.PlayOneShot(gunSound);
        EnemyBaseStats enemy = target.GetComponent<EnemyBaseStats>();
        enemy.TakeDamage(damage, transform);
        enemy.ApplyEfffects(effectsOnBullet,chanceToHit, effectDamage, effectDuration, effectDamageCooldown);
    }

    public void EnableBulletEffect(BulletEffects effectToEnable)
    {
        effectsOnBullet |= effectToEnable;
    }

}
