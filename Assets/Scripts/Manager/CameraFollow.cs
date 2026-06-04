using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform objetivo; 
    public float suavidad = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10);

    private void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + offset;
        Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, suavidad);
        transform.position = posicionSuavizada;
    }
}