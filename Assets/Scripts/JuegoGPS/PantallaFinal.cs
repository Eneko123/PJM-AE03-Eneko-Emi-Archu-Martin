using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PantallaFinal : MonoBehaviour
{
    public TextMeshProUGUI textoResultado;
    public TextMeshProUGUI textoRanking;
    public Button botonOtraVez;
    public int maxFilas = 10;

    void Awake()
    {
        botonOtraVez.onClick.AddListener(() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

    public void Mostrar(EntradaRanking yo, int posicion)
    {
        gameObject.SetActive(true);

        textoResultado.text = $"¡Fin, {yo.nombre}!\n" +
                              $"Puntos: {yo.puntos}/15\n" +
                              $"Tiempo: {FormatoTiempo(yo.tiempo)}\n" +
                              $"Posición: {posicion}º";

        var lista = RankingGPS.Ordenado();
        string tabla = "<b>RANKING</b>\n\n";
        for (int i = 0; i < lista.Count && i < maxFilas; i++)
        {
            var e = lista[i];
            string fila = $"{RankingGPS.Posicion(e)}. {e.nombre} - {e.puntos} pts - {FormatoTiempo(e.tiempo)}";
            if (e.nombre == yo.nombre) fila = $"<color=yellow>{fila}</color>";
            tabla += fila + "\n";
        }
        textoRanking.text = tabla;
    }

    string FormatoTiempo(float segundos)
    {
        int m = (int)(segundos / 60);
        float s = segundos % 60;
        return $"{m:00}:{s:00.0}";
    }
}