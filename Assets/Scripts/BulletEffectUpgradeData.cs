using UnityEngine;

public enum TypeOfBulletUpgrade {ChanceToHit, EffectDamage, EffectDuration, EffectDamageCooldown}

[CreateAssetMenu(fileName = "Bullet Upgrade", menuName = "Upgrades/New Bullet Upgrade")]
public class BulletEffectUpgradeData : ScriptableObject
{
    public ItemToUpgrade itemToUpgrade;

    public TypeOfBulletUpgrade typeOfBulletUpgrade;

    [Header("Upgrade Values")]

    [Tooltip("Use Int for damage and FLOAT for duration, DamageCooldown and ChanceToHit")]
    public float value;


}
