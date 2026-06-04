using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class InventoryHoneycombUI : MonoBehaviour
{
    [Header("Celdas del panal (hex�gonos)")]
    public Transform[] celdas; 

    [Header("Prefabs de �tems")]
    public GameObject[] flowerPrefabs; 
    public CollectibleType[] flowerTypes; 
    public GameObject jarroPrefab;

    void Start()
    {
        ActualizarInventario();
    }


    public void ActualizarInventario()
    {
        foreach (Transform celda in celdas)
        {
            foreach (Transform hijo in celda)
                Destroy(hijo.gameObject);
        }

        for (int i = 0; i < flowerTypes.Length && i < celdas.Length && i < flowerPrefabs.Length; i++)
        {
            int cantidad = Inventory.Instance.flores.ContainsKey(flowerTypes[i]) ? Inventory.Instance.flores[flowerTypes[i]] : 0;
            InstanciarItemEnCelda(flowerPrefabs[i], celdas[i], cantidad);
        }

        int tarroIdx = flowerTypes.Length;
        if (tarroIdx < celdas.Length)
            InstanciarItemEnCelda(jarroPrefab, celdas[tarroIdx], Inventory.Instance.tarros);
    }

    void InstanciarItemEnCelda(GameObject prefab, Transform celda, int cantidad)
    {
        GameObject item = Instantiate(prefab, celda);
        TMP_Text cantidadText = item.GetComponentInChildren<TMP_Text>();
        if (cantidadText != null)
            cantidadText.text = cantidad.ToString();
    }
}