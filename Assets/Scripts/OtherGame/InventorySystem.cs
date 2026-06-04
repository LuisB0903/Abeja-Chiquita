using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class InventorySystem : MonoBehaviour
{
    public List<InventorySlot> inventorySlots;
    public int inventorySize = 20;

    public static System.Action OnInventoryCganged;

    private void Awake()
    {
        inventorySlots = new List<InventorySlot>(inventorySize);
        for (int i = 0; i < inventorySize; i++)
        {
            inventorySlots.Add(new InventorySlot());
        }
    }

    public bool AddItem(ItemData item, int amount)
    {
        if (item.canStack)
        {
            InventorySlot slotToStack = FindSlot(item, false);
            if (slotToStack != null)
            {
                int remainingSpace = item.maxStackSize - slotToStack.quantity;
                if (amount <= remainingSpace)
                {
                    slotToStack.AddToStack(amount);
                    OnInventoryCganged?.Invoke();
                    return true;
                }
                else
                {
                    slotToStack.quantity = item.maxStackSize;
                    amount -= remainingSpace;
                }
            }
        }

        while (amount > 0)
        {
            InventorySlot emptySlot = FindSlot(null, true);
            if (emptySlot != null)
            {
                int amountToAdd = Mathf.Min(amount, item.maxStackSize);

                emptySlot.itemData = item;
                emptySlot.quantity = amountToAdd;

                amount -= amountToAdd;
            }
            else
            {
                Debug.Log("Inventory Full!");
                OnInventoryCganged?.Invoke();
                return false;
            }
        }

        OnInventoryCganged?.Invoke();
        return true;
    }

    private InventorySlot FindSlot(ItemData itemToFind, bool onlyEmpty)
    {
        if (onlyEmpty)
        {
            return inventorySlots.FirstOrDefault(slot => slot.itemData == null);
        }
        else
        {
            return inventorySlots.FirstOrDefault(slot => slot.itemData == itemToFind && slot.quantity < itemToFind.maxStackSize);
        }
    }
}
