using UnityEngine;

public class ObjectiveHealth : MonoBehaviour, IDamageable
{

    [Header("Stats")]
    public int maxHealth;
    public int health;
    public float regenTimer = 30f;
    private float regenCounter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PassiveRegen();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Taken Damage, Actual Health: " + health);
        if(health <= 0)
        {
            ObjectiveDestroyed();
        }
    }

    public void PassiveRegen()
    {
        if(regenCounter > 0)
        {
            regenCounter -= Time.deltaTime;
            if(regenCounter <= 0)
            {
                health += 1;
                regenCounter = regenTimer;
            }
        }
    }

    private void ObjectiveDestroyed()
    {
        Debug.Log("The Gate Has been broken");
    }
}
