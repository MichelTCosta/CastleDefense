using Unity.VisualScripting;
using UnityEngine;

public class ObjectiveShield : MonoBehaviour
{
    public static ObjectiveShield Instance;

    [Header("Base Stats")]
    public int maxHealth;
    public int health;
    public float regenTimer = 30f;
    public int regenAmount;
    private float regenCounter;

    public bool shieldBroken = false;
    public float timeToRegen;

    void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);

        
        health = maxHealth;

    }

    void Update()
    {
        PassiveRegen();
    }



    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Taken Damage on Shield, Actual Health: " + health);

        if(health <= 0)  shieldBroken = true;
        
    }

    public void PassiveRegen()
    {
        if(regenCounter > 0 && health < maxHealth && shieldBroken == false)
        {
            regenCounter -= Time.deltaTime;
            if(regenCounter <= 0)
            {
                health += regenAmount;
                regenCounter = regenTimer;
            }
        }

        if (shieldBroken)
        {
            timeToRegen -= Time.deltaTime;
            if(timeToRegen <= 0) 
            {
                shieldBroken = false;
                health = maxHealth / 3; 
                timeToRegen = 10f;
            }
        }
    }



}
