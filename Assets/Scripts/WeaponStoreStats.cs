using TMPro;
using UnityEngine;

public class WeaponStoreStats : MonoBehaviour
{
    public GameObject turretPrefab;
    public string itemName;
    public int itemPrice;
    public int itemDamage;
    public float fireRate;
    enum itemRarity{Common, Uncommon, Rare}
    [SerializeField]itemRarity rarity;

    [Header("References")]
    [SerializeField] private GameObject canvasObject;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDamageText;
    [SerializeField] private TMP_Text firerateText;
    [SerializeField] private TMP_Text rarityText;
    [SerializeField] private TMP_Text itemPriceText;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        itemNameText.text = itemName;
        itemDamageText.text = "Damage: " + itemDamage.ToString();
        firerateText.text = "FireRate: " + fireRate.ToString();
        rarityText.text = rarity.ToString();
        itemPriceText.text = "Price: " + itemPrice.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ItemBought()
    {
        
        Destroy(gameObject);
    }


}
