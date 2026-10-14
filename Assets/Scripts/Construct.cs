using UnityEngine;
using UnityEngine.InputSystem;
using System;
public class Construct : MonoBehaviour
{
    [SerializeField] private LayerMask constructLayer;
    [SerializeField] private float rayDistance;

    [SerializeField] private GameObject selectedConstruction;

    InputSystem_Actions inputActions;

    public static event Action OnWeaponPlaced;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Player.Attack.performed += CheckLayer;
        inputActions.Player.Enable();
    }

    void OnDisable()
    {
        inputActions.Player.Attack.performed -= CheckLayer;
        inputActions.Player.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CheckLayer(InputAction.CallbackContext ctx)
    {
        if(selectedConstruction == null) return;
        RaycastHit hit;
        if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, rayDistance, constructLayer))
        {
            if(hit.collider.GetComponent<SpawnConstruction>().hasConstruction) return;
            hit.collider.GetComponent<SpawnConstruction>().PlaceConstruction(selectedConstruction);
            OnWeaponPlaced?.Invoke();
            Destroy(this.gameObject);
        }
    }




}
