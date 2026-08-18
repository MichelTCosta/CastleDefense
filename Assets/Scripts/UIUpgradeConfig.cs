using System;
using Unity.VisualScripting;
using UnityEngine;

public class UIUpgradeConfig : MonoBehaviour
{

    [Header("Only assign one data")]


    [SerializeField]private UpgradeData upgradeData;
    [SerializeField]private BulletEffectUpgradeData bulletUpgradeData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void ApplyUpgrade()
    {
        if(upgradeData != null)
        {
            UpgradeManager.Instance.StatBoost(upgradeData.itemType, upgradeData.statToUpgrade, upgradeData.value);
        }
        else
        {
            UpgradeManager.Instance.BulletUpgrade(bulletUpgradeData.typeOfBulletUpgrade, bulletUpgradeData.value);
        }
    }



}
