using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    
    public List<UpgradeData> upgradeDatas = new List<UpgradeData>();
    public List<UpgradeData> chosenUpgrades = new List<UpgradeData>();

    public GameObject upgradeImgPrefab;

    public Transform upgradeScreen;


    private List<UpgradeData> randomUpgrades = new List<UpgradeData>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void OnEnable() => PlayerBase.onLevelUp += PlayerLevelUp;

    void OnDisable() => PlayerBase.onLevelUp -= PlayerLevelUp;


    // Update is called once per frame
    void Update()
    {
        
    }

    void PlayerLevelUp()
    {
        randomUpgrades.Clear();
        upgradeScreen.gameObject.SetActive(true);
        for (int i = 0; i < 3; i++)
        {
            
            int ranNum = Random.Range(0, upgradeDatas.Count);

            if (randomUpgrades.Contains(upgradeDatas[ranNum]))
            {
                i--;
                continue;
            }
            
            randomUpgrades.Add(upgradeDatas[ranNum]);

            GameObject upgradeImg =  Instantiate(upgradeImgPrefab, upgradeScreen.position, upgradeImgPrefab.transform.rotation, upgradeScreen);
            upgradeImg.GetComponent<UIUpgradeConfig>().upgradeData = upgradeDatas[ranNum];
            upgradeImg.GetComponent<UIUpgradeConfig>().parentGameObject = upgradeScreen.gameObject;

        }
        Time.timeScale = 0f;
    }

    public void RemoveUpgradeFromList(UpgradeData upgrade)
    {

        upgradeDatas.Remove(upgrade);
        
    }
    public void SaveChosenUgprades(UpgradeData upgrade)
    {
        chosenUpgrades.Add(upgrade);
    }
}
