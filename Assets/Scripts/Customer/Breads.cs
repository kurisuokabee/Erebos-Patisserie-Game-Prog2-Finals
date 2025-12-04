using UnityEngine;

public class Breads : MonoBehaviour, IInteractable
{   
    [Header("Item")]
    [SerializeField] string itemName;
    [SerializeField] int itemCost;
    
    [Header("Respawn Settings")]
    [SerializeField] bool respawn = true;
    [SerializeField] float respawnTime = 3f;
    Vector3 originalPos;
    bool pickedUp = false;

    void Start()
    {
        originalPos = transform.position;
    }
    

    public void Pick(PlayerInventory inventory)
    {   
        if (pickedUp) return;
        if (inventory.heldItem != null) return;

        //Make a copy of the item
        GameObject go = Instantiate(gameObject);
        inventory.PickItem(itemName, go, itemCost);

        pickedUp = true;

        // Hide the original item
        gameObject.SetActive(false);

        if (respawn)
            Invoke(nameof(Respawn), respawnTime);
    }

    public void Respawn()
    {
        pickedUp = false;
        transform.position = originalPos;
        gameObject.SetActive(true);
    }

    
}
