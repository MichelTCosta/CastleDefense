using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ShopRotation : MonoBehaviour
{
    public List<GameObject> shopTurretsCommon = new List<GameObject>();
    public List<GameObject> shopTurretsUncommon = new List<GameObject>();
    public List<GameObject> shopTurretsRare = new List<GameObject>();
    public Transform spawnSentryPos;

    public List<Transform> itensPos = new List<Transform>();

    private List<GameObject> spawnedTurrets = new List<GameObject>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RotateShop();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        PlayerBase.OnWeaponBought += SpawnBoughtWeapon;
    }


    void OnDisable()
    {
        PlayerBase.OnWeaponBought -= SpawnBoughtWeapon;
    }

    void SpawnBoughtWeapon(GameObject weapon)
    {

        Instantiate(weapon, spawnSentryPos.position, Quaternion.identity);
    }

    void RotateShop()
    {
        DestroyAllPreviousTurrets();
        for (int i = 0; i < itensPos.Count; i++)
        {
            int randomValue = UnityEngine.Random.Range(0 , 100);

            switch (randomValue)
            {
                case <= 50: //50%
                    //Common Item
                    int commonSelectedTurret = UnityEngine.Random.Range(0, shopTurretsCommon.Count);
                    GameObject commonSpawnedTurret = Instantiate(shopTurretsCommon[commonSelectedTurret], itensPos[i].position, shopTurretsCommon[commonSelectedTurret].transform.rotation);
                    spawnedTurrets.Add(commonSpawnedTurret);
                break;
                case > 50 and <= 85: //35 %
                    //Incommon Item
                    int unCommonSelectedTurret = UnityEngine.Random.Range(0, shopTurretsUncommon.Count);
                    GameObject uncommonSpawnedTurret = Instantiate(shopTurretsUncommon[unCommonSelectedTurret], itensPos[i].position, shopTurretsUncommon[unCommonSelectedTurret].transform.rotation);
                    spawnedTurrets.Add(uncommonSpawnedTurret);
                break;
                case > 85 and <= 100: //15%
                    //Rare Item
                    int rareSelectedTurret = UnityEngine.Random.Range(0, shopTurretsRare.Count);
                    GameObject rareSpawnedTurret = Instantiate(shopTurretsRare[rareSelectedTurret], itensPos[i].position, shopTurretsRare[rareSelectedTurret].transform.rotation);
                    spawnedTurrets.Add(rareSpawnedTurret);
                break;
            }
        }
    }

    void DestroyAllPreviousTurrets()
    {
        if(spawnedTurrets.Count > 0)
        {
            for (int i = 0; i < spawnedTurrets.Count; i++)
            {
                Destroy(spawnedTurrets[i]);

            }
            spawnedTurrets.Clear();
        }
    }





    
}
