using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{

    
    public List<GameObject> pistols;
    public List<GameObject> submachineGuns;
    public List<GameObject> assaultRifles;
    public List<GameObject> precisionRifles;
    public List<GameObject> lightMachineGuns;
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
}
