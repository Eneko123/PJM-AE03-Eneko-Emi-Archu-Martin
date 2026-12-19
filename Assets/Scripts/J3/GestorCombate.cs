using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestorCombate : MonoBehaviour
{
    public static GestorCombate Instance;

    [Header("Paneles del Canvas")]
    [SerializeField] CanvasJuegoAR uijuegogeneral;  

    public List<Criaturas> criaturas = new List<Criaturas>();
    bool combateIniciado;
    bool jugadorHaElegido;
    string accionJugador;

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
        uijuegogeneral.AbrirMV();
        Debug.Log(jugadorGana ? "VICTORIA" : "DERROTA");
    }

    public void Reiniciar()
    {
        StopAllCoroutines();

        foreach (Criaturas c in criaturas)
        {
            if (c != null) Destroy(c.gameObject);
        }

        criaturas.Clear();
        combateIniciado = false;
        jugadorHaElegido = false;
        accionJugador = null;
    }

    public void BotonAtacar() { accionJugador = "atacar"; jugadorHaElegido = true; }
    public void BotonDefender() { accionJugador = "defender"; jugadorHaElegido = true; }
}