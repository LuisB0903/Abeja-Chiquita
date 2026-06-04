using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public int id;
    public string displayName;
    public string description;
    public Sprite icon;

    [Header("Stacking")]
    public bool canStack;
    public int maxStackSize;
}
