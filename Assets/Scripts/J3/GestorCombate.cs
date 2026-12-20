using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instance;

    [Header("Paneles del Canvas")]
    public CanvasJuegoAR uijuegogeneral;  

    [Header("Objetos de gestion")]
    public List<Criaturas> criaturas = new List<Criaturas>();
    bool combateIniciado;
    bool jugadorHaElegido;
    string accionJugador;

    [Header("Estadísticas")]
    public float mejorTiempo = float.MaxValue;   // combate ganado más corto
    public float ultimoTiempo;
    public int victoriasSeguidas;
    float inicioCombate;
    float tiempoRacha;

    void Awake() { Instance = this; }

    void Start()
    {
       
    }

    public void Registrar(Criaturas c)
    {
        if (combateIniciado || criaturas.Contains(c) || criaturas.Count >= 2) return;

        c.control = criaturas.Count == 0 ? Control.Jugador : Control.NPC;
        criaturas.Add(c);

        if (criaturas.Count == 2) uijuegogeneral.AbrirMA();
    }

    public void BotonConfirmar()
    {
        if (combateIniciado || criaturas.Count < 2) return;
        combateIniciado = true;
        inicioCombate = Time.time;
        uijuegogeneral.AbrirMG();
        StartCoroutine(BucleCombate());
    }

    IEnumerator BucleCombate()
    {
        int turno = 0;
        while (criaturas[0].EstaViva() && criaturas[1].EstaViva())
        {
            Criaturas actual = criaturas[turno];
            Criaturas rival = criaturas[1 - turno];

            if (actual.control == Control.Jugador)
            {
                jugadorHaElegido = false;
                yield return new WaitUntil(() => jugadorHaElegido);

                if (accionJugador == "atacar") actual.Atacar(rival);
                else actual.Defender();
            }
            else
            {
                yield return new WaitForSeconds(1f);
                if (Random.value < 0.6f) actual.Atacar(rival);
                else actual.Defender();
            }

            yield return new WaitForSeconds(0.5f);
            turno = 1 - turno;
        }

        bool jugadorGana = criaturas.Find(c => c.control == Control.Jugador).EstaViva();
        RegistrarResultado(jugadorGana);
        uijuegogeneral.vicder = jugadorGana;
        uijuegogeneral.AbrirMV();
        Debug.Log(jugadorGana ? "VICTORIA" : "DERROTA");
    }

    public void Reiniciar()
    {
        StopAllCoroutines();
        criaturas.Clear();
        combateIniciado = false;
        jugadorHaElegido = false;
        accionJugador = null;
        ImagenAObjeto.Instance.LimpiarTodo();
    }

    void RegistrarResultado(bool jugadorGana)
    {
        ultimoTiempo = Time.time - inicioCombate;

        if (jugadorGana)
        {
            victoriasSeguidas++;
            tiempoRacha += ultimoTiempo;
            if (ultimoTiempo < mejorTiempo) mejorTiempo = ultimoTiempo;

            // Se envía en cada victoria: el proveedor solo guarda la marca si mejora la del jugador
            GameManager.instance?.FinishMinigame(3, victoriasSeguidas, tiempoRacha);
        }
        else
        {
            victoriasSeguidas = 0;
            tiempoRacha = 0f;
        }
    }
    public void ReiniciarEstadisticas()
    {
        mejorTiempo = float.MaxValue;
        ultimoTiempo = 0f;
        victoriasSeguidas = 0;
        tiempoRacha = 0f;
    }

    public void BotonAtacar() { accionJugador = "atacar"; jugadorHaElegido = true; }
    public void BotonDefender() { accionJugador = "defender"; jugadorHaElegido = true; }
}