using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    public Dictionary<CollectibleType, int> flores = new();
    public int tarros = 0;
    public int puntos = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddItem(CollectibleType tipo, int puntosGanados)
    {
        if (tipo == CollectibleType.Jar)
        {
            tarros++;
        }
        else
        {
            if (!flores.ContainsKey(tipo))
                flores[tipo] = 0;
            flores[tipo]++;
        }
        puntos += puntosGanados;
        UIManager.Instance.ActualizarHUD();
    }
}