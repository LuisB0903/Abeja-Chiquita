using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Header("Item Data")]
    [Tooltip("El ScriptableObject que define los datos del ítem.")]
    public ItemData itemData;

    [Tooltip("La cantidad de ítems a recoger.")]
    public int quantity = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            InventorySystem inventory = FindObjectOfType<InventorySystem>();

            if (inventory != null)
            {
                if (inventory.AddItem(itemData, quantity))
                {
                    Destroy(gameObject);
                }
                else
                {
                    Debug.Log("Inventory Full! Cannot pick up item.");
                }
            }
            else
            {
                Debug.Log("No find InventorySystem in the scene.");
            }
        }
    }
}
