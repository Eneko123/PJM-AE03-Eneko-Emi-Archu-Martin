using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instance;

    [Header("Paneles del Canvas")]
    public GameObject panelConfirmar; // "¿Iniciar combate?" + botón Confirmar
    public GameObject panelBotones;   // Atacar / Defender (solo jugador)
    public GameObject panelFin;       // victoria / derrota

    public List<Criaturas> criaturas = new List<Criaturas>();
    bool combateIniciado;
    bool jugadorHaElegido;
    string accionJugador;

    void Awake() { Instance = this; }

    void Start()
    {
        // Todo oculto al empezar
        panelConfirmar.SetActive(false);
        panelBotones.SetActive(false);
        panelFin.SetActive(false);
    }

    public void Registrar(Criaturas c)
    {
        if (combateIniciado || criaturas.Contains(c) || criaturas.Count >= 2) return;

        // La primera en registrarse es Jugador, la segunda NPC
        c.control = criaturas.Count == 0 ? Control.Jugador : Control.NPC;
        criaturas.Add(c);

        // Con la segunda lista, pedimos confirmación (el combate NO empieza aún)
        if (criaturas.Count == 2) panelConfirmar.SetActive(true);
    }

    // Enlazar al botón "Confirmar" del panelConfirmar
    public void BotonConfirmar()
    {
        if (combateIniciado || criaturas.Count < 2) return;
        combateIniciado = true;
        panelConfirmar.SetActive(false);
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
                panelBotones.SetActive(true);
                jugadorHaElegido = false;
                yield return new WaitUntil(() => jugadorHaElegido);
                panelBotones.SetActive(false);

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
        panelFin.SetActive(true);
        Debug.Log(jugadorGana ? "VICTORIA" : "DERROTA");
    }

    public void BotonAtacar() { accionJugador = "atacar"; jugadorHaElegido = true; }
    public void BotonDefender() { accionJugador = "defender"; jugadorHaElegido = true; }
}