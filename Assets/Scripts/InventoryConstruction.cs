using UnityEngine;
using System.Collections.Generic;
using System;

public class InventoryConstruction : MonoBehaviour
{
    public List<GameObject> turretsOwned = new List<GameObject>();

    public static event Action<GameObject> addWeapon;
    public static event Action<GameObject> removeWeapon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    



    void OnEnable()
    {
        PlayerBase.OnWeaponBought += AddToInventory;
        Construct.OnWeaponPlaced += RemoveFromInventory;
    }

    void OnDisable()
    {
        PlayerBase.OnWeaponBought -= AddToInventory;
        Construct.OnWeaponPlaced -= RemoveFromInventory;
    }

    public void AddToInventory(GameObject item)
    {
        turretsOwned.Add(item);
    }
    public void RemoveFromInventory(GameObject item)
    {
        turretsOwned.Remove(item);
    }
}
