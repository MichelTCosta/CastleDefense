using UnityEngine;
using UnityEngine.InputSystem;


public class PickUpItem : MonoBehaviour
{

    public Rigidbody rb;
    public BoxCollider boxCollider;
    public Transform item, itemContainer;
    public bool isEquipped;
    public static bool slotEmpty = true;

    public float dropForwardForce;
    public float dropUpwardForce;

    public float rayDistance;
    public LayerMask itemLayer;

    InputSystem_Actions inputActions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    /// <summary>
    /// This function is called when the object becomes enabled and active.
    /// </summary>
    void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Interact.started += RaycastPickup;
        inputActions.Player.Drop.performed += DropItem;
        Construct.OnWeaponPlaced += PlacedSentry;
    }

    void OnDisable()
    {
        
        inputActions.Player.Disable();
        inputActions.Player.Interact.started -= RaycastPickup;
        inputActions.Player.Drop.performed -= DropItem;
        Construct.OnWeaponPlaced -= PlacedSentry;
    }

    // Update is called once per frame


    public void OnEquip(Transform itemTransform, Rigidbody itemRb, BoxCollider itemCollider)
    {
        rb = itemRb;
        boxCollider = itemCollider;
        item = itemTransform;
        isEquipped = true;
        slotEmpty = false;

        rb.isKinematic = true;
        boxCollider.enabled = false;

        item.SetParent(itemContainer);
        item.GetComponent<Construct>().enabled = true;
        item.localPosition = Vector3.zero;
        item.localRotation = Quaternion.Euler(Vector3.zero);



    }

    public void OnDrop()
    {

        isEquipped = false;
        slotEmpty = true;

        rb.isKinematic = false;
        boxCollider.enabled = true;

        item.SetParent(null);
        item.localRotation = Quaternion.Euler(new Vector3(0, Camera.main.transform.localRotation.y , 0));
        item.GetComponent<Construct>().enabled = false;
        rb.AddForce(Camera.main.transform.forward * dropForwardForce, ForceMode.Impulse);
        rb.AddForce(Camera.main.transform.up * dropUpwardForce, ForceMode.Impulse);



        rb = null;
        boxCollider = null;
        item = null;
    }

    public void PlacedSentry()
    {
        isEquipped = false;
        slotEmpty = true;

        rb = null;
        boxCollider = null;
        item = null;
    }
    public void RaycastPickup(InputAction.CallbackContext ctx)
    {
        RaycastHit hit;
        if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, rayDistance, itemLayer))
        {
            if(slotEmpty == false) return;

            OnEquip(hit.collider.transform, hit.collider.GetComponent<Rigidbody>(), hit.collider.GetComponent<BoxCollider>());


        }
    }

    public void DropItem(InputAction.CallbackContext ctx)
    {
        if(slotEmpty == false)
        {
            OnDrop();
        }
    }
}
