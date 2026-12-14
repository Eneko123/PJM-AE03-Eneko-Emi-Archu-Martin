using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuEscenas : MonoBehaviour
{
    public GirarPantalla girarPantalla;
    public Button boton1, boton2, boton3, boton4;
    public int escena1 = 1, escena2 = 2, escena3 = 3, escena4 = 4;

    void Start()
    {
        boton1.onClick.AddListener(() => SceneManager.LoadScene(escena1));
        boton2.onClick.AddListener(() => SceneManager.LoadScene(escena2));
        boton3.onClick.AddListener(() => SceneManager.LoadScene(escena3));
        boton4.onClick.AddListener(() => SceneManager.LoadScene(escena4));
    }
}