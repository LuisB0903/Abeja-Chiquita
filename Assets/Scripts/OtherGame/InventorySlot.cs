using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public ItemData itemData;
    public int quantity;

    public InventorySlot(ItemData item, int amount)
    {
        itemData = item;
        quantity = amount;
    }

    public InventorySlot()
    {
        itemData = null;
        quantity = 0;
    }

    public void ClearSlot()
    {
        itemData = null;
        quantity = 0;
    }

    public void AddToStack(int amount)
    {
        quantity += amount;
    }
}