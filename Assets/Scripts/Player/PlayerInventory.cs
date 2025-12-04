using UnityEngine;

public class PlayerInventory : MonoBehaviour
{      
    [Header("Current Item Held")]
    public GameObject heldItem;
    public string heldItemName;
    public int heldItemCost;
    
    [Header("Layer Masks")]
    [SerializeField] LayerMask itemLayer;
    [SerializeField] LayerMask customerLayer;

    [SerializeField] float dropDistance = 0.7f; 

    void Update()
    {
        if (heldItem != null && Input.GetMouseButtonDown(1))
        {
            DropItem();
        }

        if (Input.GetMouseButtonDown(0))
        {
            TryPickup();

            if(heldItem != null)
            {
                TryDeliverOrder();
            }
        }
    }
    public void PickItem(string itemName, GameObject item, int itemCost)
    {   
        heldItem = item;
        heldItemName = itemName;
        heldItemCost = itemCost;

        heldItem.transform.SetParent(transform);
        heldItem.transform.localPosition = new Vector3(0, -2f, 0);

        Vector3 scale = heldItem.transform.localScale;
        scale.x -= 0.1f;
        scale.y -= 0.1f;
        heldItem.transform.localScale = scale;
    }

    public void DropItem(float dropDespawnDelay = 5f)
    {
        if (heldItem == null) return;

        GameObject dropped = heldItem;

        // Unparent the item
        heldItem.transform.SetParent(null);

        // Place it slightly in front/below the player
        Vector3 dropPos = transform.position + new Vector3(0, -dropDistance, 0);
        heldItem.transform.position = dropPos;

        // Clear player’s inventory
        heldItem = null;
        heldItemName = "";
        heldItemCost = 0;

        // Destroy after 5 seconds
        Destroy(dropped, dropDespawnDelay);
    }

    public void TryDeliverOrder()
    {   
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0f, customerLayer);

        if (hit.collider != null)
        {
            Customer customer = hit.collider.GetComponent<Customer>();
            if (customer  != null)
            {
                if (heldItemName == customer.orderName)
                {
                    customer.ReceiveOrder(heldItem, heldItemCost);
                    ClearHeldItem();
                }
                else
                {
                    Debug.Log("Wrong item delivered: " + customer.orderName);

                    string order = "Customer: This is not my order, please get  " + customer.orderName;
                    CustomerManager.instance.StartDialogue(order);
                }
            }
        }
    }

    public void ClearHeldItem()
    {
        heldItem = null;
        heldItemName = "";
        heldItemCost = 0;
    }


    void TryPickup()
    {
        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero, 0f, itemLayer);

        if (hit.collider != null)
        {
            IInteractable item = hit.collider.GetComponent<IInteractable>();
            if (item != null)
            {
                item.Pick(this);
            }
        }
    }

    
}
