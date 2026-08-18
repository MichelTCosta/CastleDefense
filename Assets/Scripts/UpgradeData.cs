using System.Collections.Generic;
using UnityEngine;


public enum UpgradeType {NewMechanic, StatBoost}
public enum ItemToUpgrade{Pistol, submachineGun, AssaultRifle, precisionRifle, lightMachineGun, Gates}
public enum StatType{health, damage, firerate}

[CreateAssetMenu(fileName = "UpgradeName", menuName = "Upgrades/New Upgrade")]
public class UpgradeData : ScriptableObject
{

    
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






}
