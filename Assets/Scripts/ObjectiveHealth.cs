using UnityEngine;

public class ObjectiveHealth : MonoBehaviour, IDamageable
{

    [Header("Stats")]
    [SerializeField]private int Health;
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
        Health -= damage;
        Debug.Log("Taken Damage, Actual Health: " + Health);
        if(Health <= 0)
        {
            ObjectiveDestroyed();
        }
    }

    private void ObjectiveDestroyed()
    {
        Debug.Log("The Gate Has been broken");
    }
}
