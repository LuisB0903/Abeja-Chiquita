using UnityEngine;

public enum CollectibleType
{
    Flower_Rosa,
    Flower_Girasol,
    Flower_Tulipan,
    Jar
}

public class Collectible : MonoBehaviour
{
    public CollectibleType tipo;
    public int puntosMin = 1;
    public int puntosMax = 5;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int puntos = Random.Range(puntosMin, puntosMax + 1);
            Inventory.Instance.AddItem(tipo, puntos);
            Destroy(gameObject);
        }
    }
}