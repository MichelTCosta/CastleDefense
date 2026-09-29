using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBase : MonoBehaviour
{
    [SerializeField]private float levelUpXPMultiplier;
    public int nextLevelXP;
    public int actualXP;
    public int lvl;


    public static event Action<GameObject> OnWeaponBought;
    public static event Action onLevelUp;
    public int playerMoney;

    [Header("Raycast settings")]
    [SerializeField]private float rayDistance;
    [SerializeField]private LayerMask shopItemLayer;


    InputSystem_Actions inputActions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        inputActions = new InputSystem_Actions();

    }
    

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        EnemyBaseStats.OnEnemyKilled += EnemyDeathRewards;
        EnemyBaseStats.OnMonsterDropMoney += AddMoney;
        inputActions.Player.Interact.started += BuyShopItem;
        inputActions.Player.Enable();
    }

    void OnDisable()
    {
        EnemyBaseStats.OnEnemyKilled -= EnemyDeathRewards;
        EnemyBaseStats.OnMonsterDropMoney -= AddMoney;
        inputActions.Player.Interact.started -= BuyShopItem;
        inputActions.Player.Disable();
    } 

    void BuyShopItem(InputAction.CallbackContext ctx)
    {
        RaycastHit hit;

        if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, rayDistance, shopItemLayer))
        {
            Debug.Log("Shop Item Detected");
            WeaponStoreStats shopWeapon = hit.collider.GetComponent<WeaponStoreStats>();
            if(playerMoney < shopWeapon.itemPrice) return; //Colocar um som para que o jogador saiba que nao tem dinheiro o suficiente
            shopWeapon.ItemBought();
            OnWeaponBought?.Invoke(shopWeapon.turretPrefab);
            playerMoney -= shopWeapon.itemPrice;

        }
    }




    public void EnemyDeathRewards(int Experience)
    {

        actualXP += Experience;

        if(actualXP >= nextLevelXP)
        {
            LevelUp();
        }
    }

    public void AddMoney(int value)
    {
        playerMoney += value;
    }

    public void RemoveMoney(int value)
    {
        playerMoney -= value;
    }


    private void LevelUp()
    {
        lvl++;
        onLevelUp?.Invoke();
        float newXP = nextLevelXP * levelUpXPMultiplier;
        nextLevelXP = (int)newXP;
        actualXP = 0;
        
    }


}
