using System.Collections.Generic;
using UnityEngine;


public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;
    public List<GameObject> allWeapons = new List<GameObject>();
    public List<GameObject> pistols = new List<GameObject>();
    public List<GameObject> submachineGuns = new List<GameObject>();
    public List<GameObject> assaultRifles = new List<GameObject>();
    public List<GameObject> precisionRifles = new List<GameObject>();
    public List<GameObject> lightMachineGuns = new List<GameObject>();
    public ObjectiveHealth gateObjective;


    public Transform spawnedMechanics;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);
        
    }

    public void AddWeapon(ItemToUpgrade itemType, GameObject item)
    {
        switch (itemType)
        {
            case ItemToUpgrade.Pistol:
                pistols.Add(item);
            break;
            case ItemToUpgrade.submachineGun:
                submachineGuns.Add(item);
            break;
            case ItemToUpgrade.AssaultRifle:
                assaultRifles.Add(item);
            break;
            case ItemToUpgrade.precisionRifle:
                precisionRifles.Add(item);
            break;
            case ItemToUpgrade.lightMachineGun:
                lightMachineGuns.Add(item);
            break;
        }
    }
    public void RemoveWeapon(ItemToUpgrade itemType, GameObject item)
    {
        switch (itemType)
        {
            case ItemToUpgrade.Pistol:
                pistols.Remove(item);
            break;
            case ItemToUpgrade.submachineGun:
                submachineGuns.Remove(item);
            break;
            case ItemToUpgrade.AssaultRifle:
                assaultRifles.Remove(item);
            break;
            case ItemToUpgrade.precisionRifle:
                precisionRifles.Remove(item);
            break;
            case ItemToUpgrade.lightMachineGun:
                lightMachineGuns.Remove(item);
            break;
        }
    }




    public void StatBoost(ItemToUpgrade itemType,StatType typeOfUpgrade ,float value)
    {
        switch (itemType, typeOfUpgrade)
        {

            //Weapons
            case (ItemToUpgrade.Pistol, StatType.damage):
                foreach (var item in pistols) item.GetComponent<StacionaryWeapon>().damage += (int)value;
            break;
            case (ItemToUpgrade.Pistol, StatType.firerate):
                foreach (var item in pistols) item.GetComponent<StacionaryWeapon>().rateOfFire -= value;
            break;

            case (ItemToUpgrade.submachineGun, StatType.damage):
                foreach (var item in submachineGuns) item.GetComponent<StacionaryWeapon>().damage += (int)value;
            break;
            case (ItemToUpgrade.submachineGun, StatType.firerate):
                foreach (var item in submachineGuns) item.GetComponent<StacionaryWeapon>().rateOfFire -= value;
            break;

            case (ItemToUpgrade.AssaultRifle, StatType.damage):
                foreach (var item in assaultRifles) item.GetComponent<StacionaryWeapon>().damage += (int)value;
            break;
            case (ItemToUpgrade.AssaultRifle, StatType.firerate):
                foreach (var item in assaultRifles) item.GetComponent<StacionaryWeapon>().rateOfFire -= value;
            break;

            case (ItemToUpgrade.precisionRifle, StatType.damage):
                foreach (var item in precisionRifles) item.GetComponent<StacionaryWeapon>().damage += (int)value;
            break;
            case (ItemToUpgrade.precisionRifle, StatType.firerate):
                foreach (var item in precisionRifles) item.GetComponent<StacionaryWeapon>().rateOfFire -= value;
            break;

            case (ItemToUpgrade.lightMachineGun, StatType.damage):
                foreach (var item in lightMachineGuns) item.GetComponent<StacionaryWeapon>().damage += (int)value;
            break;
            case (ItemToUpgrade.lightMachineGun, StatType.firerate):
                foreach (var item in lightMachineGuns) item.GetComponent<StacionaryWeapon>().rateOfFire -= value;
            break;

            //Objective
            case(ItemToUpgrade.Gates , StatType.health):
                gateObjective.maxHealth += (int)value;
            break;
        }
    }


    public void BulletUpgrade(TypeOfBulletUpgrade typeOfBullet, BulletEffects bulletEffects ,float value)
    {
        UpdateAllWeaponsList();

        switch (typeOfBullet)
        {
            case TypeOfBulletUpgrade.ChanceToHit:
                foreach (var weapon in allWeapons) weapon.GetComponent<StacionaryWeapon>().chanceToHit = value;
            break;

            case TypeOfBulletUpgrade.EffectDamage:
                foreach (var weapon in allWeapons) weapon.GetComponent<StacionaryWeapon>().effectDamage = (int)value;
            break;

            case TypeOfBulletUpgrade.EffectDuration:
                foreach (var weapon in allWeapons) weapon.GetComponent<StacionaryWeapon>().effectDuration = value;
            break;

            case TypeOfBulletUpgrade.EffectDamageCooldown:
                foreach (var weapon in allWeapons) weapon.GetComponent<StacionaryWeapon>().effectDamageCooldown = value;
            break;
            case TypeOfBulletUpgrade.ApplyEffect:
                foreach (var weapon in allWeapons) weapon.GetComponent<StacionaryWeapon>().EnableBulletEffect(bulletEffects);
            break;

        }

    }

    void UpdateAllWeaponsList()
    {
        allWeapons.Clear();

        allWeapons.AddRange(pistols);
        allWeapons.AddRange(submachineGuns);
        allWeapons.AddRange(assaultRifles);
        allWeapons.AddRange(precisionRifles);
        allWeapons.AddRange(lightMachineGuns);
    }

    public void NewMechanic(GameObject MechanicObject)
    {
        Instantiate(MechanicObject, spawnedMechanics);
    }
}
