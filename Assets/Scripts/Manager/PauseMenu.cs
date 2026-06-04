using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject menuPanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    public void TogglePause()
    {
        bool isPaused = Time.timeScale == 0;
        Time.timeScale = isPaused ? 1 : 0;
        menuPanel.SetActive(!isPaused);
    }

    public void Reanudar() => TogglePause();
    public void IrAlMenuPrincipal() => SceneManager.LoadScene(0);
    public void Salir() => Application.Quit();
}