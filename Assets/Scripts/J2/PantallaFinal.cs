using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PantallaFinal : MonoBehaviour
{
    public TextMeshProUGUI textoResultado;
  
    public Button botonOtraVez;


    void Awake()
    {
        botonOtraVez.onClick.AddListener(() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

    public void Mostrar(string nombre, int puntos, float tiempo)
    {
        gameObject.SetActive(true);
        textoResultado.text = $"¡Fin, {nombre}!\n" +
                              $"Puntos: {puntos}/15\n" +
                              $"Tiempo: {FormatoTiempo(tiempo)}";
    }

    string FormatoTiempo(float segundos)
    {
        int m = (int)(segundos / 60);
        float s = segundos % 60;
        return $"{m:00}:{s:00.0}";
    }
}