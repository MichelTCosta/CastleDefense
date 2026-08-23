using System.Collections.Generic;
using UnityEngine;


public enum UpgradeType {NewMechanic, StatBoost, BulletBoost}
public enum ItemToUpgrade{None, Pistol, submachineGun, AssaultRifle, precisionRifle, lightMachineGun, Gates}
public enum StatType{none, health, damage, firerate}
public enum TypeOfBulletUpgrade {ChanceToHit, EffectDamage, EffectDuration, EffectDamageCooldown, ApplyEffect}

[CreateAssetMenu(fileName = "UpgradeName", menuName = "Upgrades/New Upgrade")]
public class UpgradeData : ScriptableObject
{

    public bool oneTimeUpgrade = false;
    public string upgradeName;

    public UpgradeType typeOfTheUpgrade;
    public string UpgradeDescription;



    [Header("Necessary For Upgrade")]

    [Tooltip("List of Upgrades already chosen to this new upgrade")]
    public List<UpgradeData> necessaryUpgrades;



    [Header("StatBoost Config")]
    public StatType statToUpgrade;
    public ItemToUpgrade itemType;


    [Tooltip("Use INT values to damage and health, and use FLOAT values to firerate")]
    public float value;

    [Header("Mechanic Config")]

    public GameObject mechanicObject;

    [Header("BulletUpgrade")]

    public TypeOfBulletUpgrade typeOfBulletUpgrade;

    [Tooltip("Use Int for damage and FLOAT for duration, DamageCooldown and ChanceToHit")]
    public float bulletValue;

    [Tooltip("Let it normal if there is no effect to add")]
    public BulletEffects bulletEffectToAdd;






}
