using UnityEngine;

public class GestorCombate : MonoBehaviour
{
    public Criaturas jugador;
    public Criaturas enemigo;

    private bool turnoJugador = true;
    private bool combateTerminado = false;

    void Start()
    {
        Debug.Log("¡Comienza el combate!");
    }

    // Llama a este método desde un botón de la UI
    public void BotonAtacar()
    {
        if (combateTerminado || !turnoJugador) return;

        EjecutarAtaque(jugador, enemigo);
        FinalizarTurno();
    }

    void EjecutarAtaque(Criaturas atacante, Criaturas objetivo)
    {
        int dano = objetivo.RecibirAtaque(atacante.ataque);

        if (dano == 0)
            Debug.Log($"{atacante.nombre} ataca, pero {objetivo.nombre} bloquea todo el daño.");
        else
            Debug.Log($"{atacante.nombre} causa {dano} de daño a {objetivo.nombre}. Vida restante: {objetivo.vida}");
    }

    void FinalizarTurno()
    {
        if (!enemigo.EstaVivo)
        {
            Terminar("¡Ganaste!");
            return;
        }

        turnoJugador = false;
        Invoke(nameof(TurnoEnemigo), 1f); // pequeña pausa para que se vea natural
    }

    void TurnoEnemigo()
    {
        EjecutarAtaque(enemigo, jugador);

        if (!jugador.EstaVivo)
        {
            Terminar("Perdiste...");
            return;
        }

        turnoJugador = true;
    }

    void Terminar(string mensaje)
    {
        combateTerminado = true;
        Debug.Log(mensaje);
    }
}