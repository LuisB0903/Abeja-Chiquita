using UnityEngine;

public class InventoryTest : MonoBehaviour
{
    public InventorySystem inventorySystem;
    public ItemData potionItem;
    public ItemData swordItem;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            inventorySystem.AddItem(potionItem, 5);
            Debug.Log("Added 5 Potions");
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            inventorySystem.AddItem(swordItem, 1);
            Debug.Log("Added 1 Sword");
        }
    }
}
