
using UnityEngine;
using UnityEngine.SceneManagement;

public class GirarPantalla : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += AlCargarEscena;

        CambiarOrientacion();
    }

    public void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        CambiarOrientacion();
    }

    private void CambiarOrientacion()
    {
        string escena = SceneManager.GetActiveScene().name;

        if (escena == "J1")
        {
            // J1 en horizontal
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }
        else
        {
            // Todas las demás escenas en vertical
            Screen.orientation = ScreenOrientation.Portrait;
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }
}
