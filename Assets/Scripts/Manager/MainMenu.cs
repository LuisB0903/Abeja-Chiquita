using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Jugar() => SceneManager.LoadScene(1);
    public void Opciones() { }
    public void Salir() => Application.Quit();
}