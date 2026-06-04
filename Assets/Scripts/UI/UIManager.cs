using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    public TMP_Text puntosText;
    public GameObject inventarioPanel;
    public InventoryHoneycombUI inventarioHoneycombUI; 
    PauseMenu pauseMenu;

    void Awake()
    {
        Instance = this;
        pauseMenu = GetComponent<PauseMenu>();
    }

    public void ActualizarHUD()
    {
        puntosText.text = "Puntos: " + Inventory.Instance.puntos;
        inventarioHoneycombUI?.ActualizarInventario();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            bool isPaused = Time.timeScale == 0;
            Time.timeScale = isPaused ? 1 : 0;
            inventarioPanel.SetActive(!inventarioPanel.activeSelf);
        }
    }
}