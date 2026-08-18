using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    
    public List<UpgradeData> upgradeDatas = new List<UpgradeData>();
    public List<BulletEffectUpgradeData> bulletUpgradeData = new List<BulletEffectUpgradeData>(); //Possivelmente terei que refazer para ter so uma data de upgrade para balas 
                                                                        // e normais ou terei que achar uma solução para escolher randomicamnete os upgrades para o jogador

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
        
    }
}
