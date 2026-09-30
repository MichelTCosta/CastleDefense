using Unity.VisualScripting;
using UnityEngine;

[System.Flags]
public enum BulletEffects
{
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
    [SerializeField] private GameObject gunFlare;
    [SerializeField] private Transform barrelEnd;

    [Header("Recoil Config")]
    [SerializeField] private float recoilDelay = 0.1f;       // Delay before recoil starts recovering
    [SerializeField] private float recoilForce = 5f;        // How much recoil is added per shot
    [SerializeField] private float maxRecoilAngle = 25f;    // THE ABSOLUTE MAXIMUM LIMIT
    [SerializeField] private float recoverySpeed = 10f;     // How fast it returns to center

    [Header("References")]
    public Transform target;
    [SerializeField] private Transform weaponHolder;
    private EnemyWaveSpawner waveSpawner;
    private AudioSource audioSource;

    // Recoil state tracking vars
    private float currentRecoilAngle = 0f;
    private float delayTimer = 0f;
    private bool isRecovering = true;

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

    void Update()
    {
        if (waveSpawner.closestTarget != null)
        {
            target = waveSpawner.closestTarget;
        }

        HandleRecoilLogic();
        AttackTarget();
    }

    void HandleRecoilLogic()
    {
        // Only look at the target if the weapon is stable (no active recoil)
        if (currentRecoilAngle <= 0.05f && target != null)
        {
            weaponHolder.LookAt(target);
            currentRecoilAngle = 0f; // Snaps exactly to 0
        }
        else
        {
            // If there's recoil, we handle the cooldown delay and recovery
            if (!isRecovering)
            {
                delayTimer -= Time.deltaTime;
                if (delayTimer <= 0f)
                {
                    isRecovering = true;
                }
            }

            if (isRecovering)
            {
                // Smoothly returns back to 0
                currentRecoilAngle = Mathf.Lerp(currentRecoilAngle, 0f, Time.deltaTime * recoverySpeed);
            }

            // Apply the accumulated recoil on top of the weapon holder's current direction
            // Using localRotation ensures it tilts upwards relative to where it locked
            weaponHolder.localRotation = Quaternion.Euler(-currentRecoilAngle, weaponHolder.localEulerAngles.y, weaponHolder.localEulerAngles.z);
        }
    }

    void AttackTarget()
    {
        if (target == null) return;
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + rateOfFire;       
        }
    }

    void Shoot()
    {
        audioSource.pitch = Random.Range(0.8f, 1.1f);
        audioSource.PlayOneShot(gunSound);
        GameObject gunVfx = Instantiate(gunFlare, barrelEnd.position, barrelEnd.transform.rotation, barrelEnd);
        Destroy(gunVfx, .12f);
        
        EnemyBaseStats enemy = target.GetComponent<EnemyBaseStats>();
        enemy.TakeDamage(damage, transform);
        enemy.ApplyEfffects(effectsOnBullet, chanceToHit, effectDamage, effectDuration, effectDamageCooldown);

        // Add recoil force from the shot
        currentRecoilAngle += recoilForce;
        
        // HARD CAP: Never lets the weapon kick past this point
        currentRecoilAngle = Mathf.Clamp(currentRecoilAngle, 0f, maxRecoilAngle);

        // Reset delay timer before recovery starts
        delayTimer = recoilDelay;
        isRecovering = false;
    }

    public void EnableBulletEffect(BulletEffects effectToEnable)
    {
        effectsOnBullet |= effectToEnable;
    }
}
