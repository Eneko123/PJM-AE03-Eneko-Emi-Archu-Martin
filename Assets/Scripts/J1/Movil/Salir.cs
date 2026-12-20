using UnityEngine;
using UnityEngine.SceneManagement;

public class Salir : MonoBehaviour
{
    public GameManager gm;
    public Player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gm = GameManager.instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SalirAlMenu()
    {
        gm.FinishMinigame(1, player.puntuacion, player.tiempo);
        SceneManager.LoadScene("MainMenu");
    }
}
