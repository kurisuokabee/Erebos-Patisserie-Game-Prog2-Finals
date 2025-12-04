using UnityEngine;

public class Cakes : MonoBehaviour, IInteractable
{   
    [Header("Item")]
    [SerializeField] string itemName;
    [SerializeField] int itemCost;
    [SerializeField] GameObject itemPrefab;
    [SerializeField] Sprite[] sprite;

    [Header("Respawn Settings")]
    [SerializeField] bool respawn = true;
    [SerializeField] float respawnTime = 3f;

    bool pickedUp = false;

    public void Pick(PlayerInventory inventory)
    {
        if (pickedUp) return;
        if (inventory.heldItem != null) return;

        GameObject go = Instantiate(itemPrefab);
        go.GetComponent<SpriteRenderer>().sprite = sprite[Random.Range(0, sprite.Length)];
        inventory.PickItem(itemName, go, itemCost);

        pickedUp = true;

        if (respawn)
            Invoke(nameof(Respawn), respawnTime);
    }

    public void Respawn()
    {
        pickedUp = false;
    }

   
}
