using UnityEngine;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    public InventorySystem inventorySystem; // El sistema del inventario
    public GameObject slotPrefab; // Prefab del Slot del Inventario
    public Transform gridLayaout; // El Objeto que contiene Slot Grid

    private List<SlotUI> uiSlots = new List<SlotUI>();

    private void Start()
    {
        InventorySystem.OnInventoryCganged += UpdateUI;
        InitializeInventoryUI();
    }

    private void OnDestroy()
    {
        InventorySystem.OnInventoryCganged -= UpdateUI;
    }

    private void InitializeInventoryUI()
    {
        for (int i = 0; i < inventorySystem.inventorySize; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, gridLayaout);
            uiSlots.Add(newSlot.GetComponent<SlotUI>());
        }
        UpdateUI();
    }

    public void UpdateUI()
    {
        Debug.Log("UI Update Called");
        for (int i = 0; i < uiSlots.Count; i++)
        {
            uiSlots[i].UpdateSlot(inventorySystem.inventorySlots[i]);
        }
    }


}
