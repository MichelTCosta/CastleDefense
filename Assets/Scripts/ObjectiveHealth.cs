using UnityEngine;

public class ObjectiveHealth : MonoBehaviour, IDamageable
{

    [Header("Stats")]
    public int maxHealth;
    public int health;
    public float regenTimer = 30f;


    [Header("Upgrades")]

    public bool shieldActive;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TakeDamage(int damage, Transform attacker)
    {
        if(SpikesOnObjective.Instance != null) SpikesOnObjective.Instance.ReturnDamage(attacker.GetComponent<EnemyBaseStats>());

        
        if(ObjectiveShield.Instance != null && ObjectiveShield.Instance.health > 0)
        {
            ObjectiveShield.Instance.TakeDamage(damage);

        }
        if(ObjectiveShield.Instance == null || ObjectiveShield.Instance.shieldBroken)
        {
            health -= damage;
            Debug.Log("Taken Damage, Actual Health: " + health);

            if(health <= 0) ObjectiveDestroyed();
        } 

        
    }

    public void HealDamage(int heal)
    {
        health += heal;

        if(health > maxHealth) health = maxHealth;
    }



    private void ObjectiveDestroyed()
    {
        Debug.Log("The Gate Has been broken");
    }
}
