using System.Collections.Generic;
using UnityEngine;


public class UpgradeManager : MonoBehaviour
{

    public List<GameObject> allWeapons = new List<GameObject>();
    public List<GameObject> pistols = new List<GameObject>();
    public List<GameObject> submachineGuns = new List<GameObject>();
    public List<GameObject> assaultRifles = new List<GameObject>();
    public List<GameObject> precisionRifles = new List<GameObject>();
    public List<GameObject> lightMachineGuns = new List<GameObject>();
    public ObjectiveHealth gateObjective;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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


    public void BulletUpgrade(TypeOfBulletUpgrade typeOfBullet, float value)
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
        
    }
}
