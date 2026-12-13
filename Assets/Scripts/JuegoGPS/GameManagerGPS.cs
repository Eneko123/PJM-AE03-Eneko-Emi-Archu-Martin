using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManagerGPS : MonoBehaviour
{
    public static GameManagerGPS Instance;

    [Header("Banco de preguntas (mínimo 15)")]
    public List<PreguntasData> bancoPreguntas;

    public const int NUM_SITIOS = 3;
    public const int PREGUNTAS_POR_SITIO = 5;

    public string nombreJugador;
    public bool jugando;
    public float tiempo;
    public PantallaFinal pantallaFinal;

    // Preguntas asignadas a cada sitio
    public List<PreguntasData>[] preguntasSitio = new List<PreguntasData>[NUM_SITIOS];
    int[] puntosSitio = new int[NUM_SITIOS];
    int[] indicePregunta = new int[NUM_SITIOS];
    bool[] sitioCompletado = new bool[NUM_SITIOS];

    void Awake() { Instance = this; }

    void Update()
    {
        if (jugando) tiempo += Time.deltaTime;
    }

    public void EmpezarPartida(string nombre)
    {

        if (bancoPreguntas.Count < NUM_SITIOS * PREGUNTAS_POR_SITIO)
        {
            Debug.LogError("Faltan preguntas en el banco");
            return;
        }
        nombreJugador = nombre;
        tiempo = 0;
        var mezcla = bancoPreguntas.OrderBy(_ => Random.value).ToList();
        for (int s = 0; s < NUM_SITIOS; s++)
        {
            preguntasSitio[s] = mezcla.GetRange(s * PREGUNTAS_POR_SITIO, PREGUNTAS_POR_SITIO);
            puntosSitio[s] = 0;
            indicePregunta[s] = 0;
            sitioCompletado[s] = false;
        }
        jugando = true;
    }

    /*public PreguntasData PreguntaActual(int sitio)
    {
        if (sitioCompletado[sitio]) return null;
        return preguntasSitio[sitio][indicePregunta[sitio]];
    }
    */

    // Devuelve true si acierta
    public bool Responder(int sitio, int opcion)
    {
        bool acierto = opcion == PreguntaActual(sitio).indiceCorrecta;
        if (acierto) puntosSitio[sitio]++;
        indicePregunta[sitio]++;
        if (indicePregunta[sitio] >= PREGUNTAS_POR_SITIO)
        {
            sitioCompletado[sitio] = true;
            if (sitioCompletado.All(c => c)) TerminarPartida();
        }
        return acierto;
    }

    // Se aleja antes de acabar: pierde progreso, mismas 5 preguntas
    public void AbandonarSitio(int sitio)
    {
        if (sitioCompletado[sitio]) return;
        puntosSitio[sitio] = 0;
        indicePregunta[sitio] = 0;
    }

    public bool SitioCompletado(int sitio) => sitioCompletado[sitio];
    public int PuntosTotales() => puntosSitio.Sum();

    void TerminarPartida()
    {
        jugando = false;
        var entrada = RankingGPS.Añadir(nombreJugador, PuntosTotales(), tiempo);
        int pos = RankingGPS.Posicion(entrada);
        pantallaFinal.Mostrar(entrada, pos);
        Debug.Log($"Fin: {entrada.nombre} {entrada.puntos} puntos en {entrada.tiempo}s. Posición {pos}");
        // Paso siguiente: mostrar esto en la pantalla final
    }

    public PreguntasData PreguntaActual(int sitio)
    {
        if (sitioCompletado[sitio]) return null;
        return preguntasSitio[sitio][indicePregunta[sitio]];
    }

    public int NumeroPregunta(int sitio) => indicePregunta[sitio] + 1;
}