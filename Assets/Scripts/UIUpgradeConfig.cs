using TMPro;
using UnityEngine;
using System;

public class UIUpgradeConfig : MonoBehaviour
{

    public UpgradeData upgradeData;

    public TMP_Text upgradeName;
    public TMP_Text upgradeDescription;
    public static event Action onUpgradeSelected;
    [HideInInspector]public GameObject parentGameObject;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        upgradeName.text = upgradeData.upgradeName;
        upgradeDescription.text = upgradeData.UpgradeDescription;


    }

    /// <summary>
    /// This function is called when the behaviour becomes disabled or inactive.
    /// </summary>
    void OnDisable()
    {
        Destroy(gameObject);
    }




    public void ApplyUpgrade( )
    {
        if(upgradeData != null)
        {

            if(upgradeData.typeOfTheUpgrade == UpgradeType.BulletBoost) 
                UpgradeManager.Instance.BulletUpgrade(upgradeData.typeOfBulletUpgrade,upgradeData.bulletEffectToAdd ,upgradeData.bulletValue);

            if(upgradeData.typeOfTheUpgrade == UpgradeType.StatBoost) 
                UpgradeManager.Instance.StatBoost(upgradeData.itemType, upgradeData.statToUpgrade, upgradeData.value);
  
            if(upgradeData.typeOfTheUpgrade == UpgradeType.NewMechanic)
                UpgradeManager.Instance.NewMechanic(upgradeData.mechanicObject);

            onUpgradeSelected?.Invoke();
            Time.timeScale = 1f;
            DeleteOneTimeUpgrade();
            SaveChosenUpgrade();
            parentGameObject.SetActive(false);


        }

    }

    private void DeleteOneTimeUpgrade()
    {
        if (upgradeData.oneTimeUpgrade)
        {
            GameManager.Instance.RemoveUpgradeFromList(upgradeData);

        }
    }

    private void SaveChosenUpgrade()
    {
        GameManager.Instance.SaveChosenUgprades(upgradeData);
    }



}
