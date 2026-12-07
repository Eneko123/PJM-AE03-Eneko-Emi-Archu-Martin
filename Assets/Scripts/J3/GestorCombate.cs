using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instance;

    public GameObject panelBotones;   // botones Atacar/Defender del canvas
    public GameObject panelFin;       // pantalla de victoria/derrota

    List<Criaturas> criaturas = new List<Criaturas>();
    bool jugadorHaElegido;
    string accionJugador;

    void Awake() { Instance = this; }

    public void Registrar(Criaturas c)
    {
        if (criaturas.Contains(c) || criaturas.Count >= 2) return;

        // El primero en registrarse es Jugador, el segundo NPC
        c.control = criaturas.Count == 0 ? Control.Jugador : Control.NPC;
        criaturas.Add(c);

        if (criaturas.Count == 2) StartCoroutine(BucleCombate());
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
                yield return new WaitUntil(() => jugadorHaElegido); // espera al botón
                panelBotones.SetActive(false);

                if (accionJugador == "atacar") actual.Atacar(rival);
                else actual.Defender();
            }
            else
            {
                yield return new WaitForSeconds(1f);
                if (Random.value < 0.6f) actual.Atacar(rival);   // aleatorio
                else actual.Defender();
            }

            yield return new WaitForSeconds(0.5f);
            turno = 1 - turno;
        }

        bool jugadorGana = criaturas.Find(c => c.control == Control.Jugador).EstaViva();
        panelFin.SetActive(true);
        Debug.Log(jugadorGana ? "VICTORIA" : "DERROTA");
    }

    // Se enlazan a los botones del Canvas (OnClick)
    public void BotonAtacar() { accionJugador = "atacar"; jugadorHaElegido = true; }
    public void BotonDefender() { accionJugador = "defender"; jugadorHaElegido = true; }
}