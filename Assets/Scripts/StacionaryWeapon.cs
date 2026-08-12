using UnityEngine;

public class StacionaryWeapon : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField]private int damage;
    [SerializeField]private float rateOfFire;
    private float nextFireTime;


    [Header("References")]
    public Transform target;
    [SerializeField]private Transform weaponHolder;
    private EnemyWaveSpawner waveSpawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveSpawner = FindFirstObjectByType<EnemyWaveSpawner>();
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
        target.GetComponent<EnemyBaseStats>().TakeDamage(damage);
    }

}
