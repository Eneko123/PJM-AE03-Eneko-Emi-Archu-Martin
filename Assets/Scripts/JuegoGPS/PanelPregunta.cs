using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelPregunta : MonoBehaviour
{
    public TextMeshProUGUI textoPregunta;
    public TextMeshProUGUI textoContador;
    public TextMeshProUGUI textoResultado;
    public Button[] opciones = new Button[5];

    int sitio;
    bool esperando;

    public void Abrir(int sitioIndex)
    {
        sitio = sitioIndex;
        gameObject.SetActive(true);
        MostrarPregunta();
    }

    void MostrarPregunta()
    {
        var p = GameManagerGPS.Instance.PreguntaActual(sitio);
        if (p == null) { gameObject.SetActive(false); return; }

        textoPregunta.text = p.enunciado;
        textoContador.text = $"{GameManagerGPS.Instance.NumeroPregunta(sitio)}/5";
        textoResultado.text = "";
        esperando = false;

        for (int i = 0; i < opciones.Length; i++)
        {
            int idx = i;
            opciones[i].GetComponentInChildren<TextMeshProUGUI>().text = p.opciones[i];
            opciones[i].onClick.RemoveAllListeners();
            opciones[i].onClick.AddListener(() => Elegir(idx));
            opciones[i].interactable = true;
        }
    }

    void Elegir(int idx)
    {
        if (esperando) return;
        esperando = true;

        var p = GameManagerGPS.Instance.PreguntaActual(sitio);
        bool acierto = idx == p.indiceCorrecta;
        GameManagerGPS.Instance.Responder(sitio, idx);

        foreach (var b in opciones) b.interactable = false;
        textoResultado.text = acierto ? "¡Correcto! +1" : $"Fallo. Era: {p.opciones[p.indiceCorrecta]}";
        textoResultado.color = acierto ? Color.green : Color.red;

        StartCoroutine(Siguiente());
    }

    IEnumerator Siguiente()
    {
        yield return new WaitForSeconds(1.5f);
        MostrarPregunta();
    }

    public int SitioActual => gameObject.activeSelf ? sitio : -1;

    public void Cerrar()
    {
        StopAllCoroutines();
        gameObject.SetActive(false);
    }
}