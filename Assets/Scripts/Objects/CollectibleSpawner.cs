using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    [Header("Prefabs de flores")]
    public GameObject[] flowerPrefabs;
    public GameObject jarPrefab;
    public Camera mainCamera;
    public float margen = 1f;
    public float intervalo = 2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnCollectible), 0f, intervalo);
    }

    void SpawnCollectible()
    {
        Vector3 esquinaInferiorIzq = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, mainCamera.nearClipPlane));
        Vector3 esquinaSuperiorDer = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, mainCamera.nearClipPlane));

        float minX = esquinaInferiorIzq.x + margen;
        float maxX = esquinaSuperiorDer.x - margen;
        float minY = esquinaInferiorIzq.y + margen;
        float maxY = esquinaSuperiorDer.y - margen;

        Vector2 pos = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));

        GameObject prefab;
        if (Random.value < 0.7f)
        {
            int idx = Random.Range(0, flowerPrefabs.Length);
            prefab = flowerPrefabs[idx];
        }
        else
        {
            prefab = jarPrefab;
        }

        Instantiate(prefab, pos, Quaternion.identity);
    }
}