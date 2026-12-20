using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class VolverMenu : MonoBehaviour
{
    public string escenaMenu = "MainMenu";

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Volver);
    }

    void Volver()
    {
        // Sale a mitad de partida: no se guarda nada en el ranking
        if (GameManager.instance != null)
            GameManager.instance.ChangeScene(escenaMenu);
        else
            SceneManager.LoadScene(escenaMenu);
    }
}