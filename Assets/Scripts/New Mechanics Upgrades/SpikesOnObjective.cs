using UnityEngine;

public class SpikesOnObjective : MonoBehaviour
{
    public static SpikesOnObjective Instance;
    public int damage;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ReturnDamage(EnemyBaseStats enemy)
    {
        enemy.TakeDamage(damage, transform);
    }
}
