using UnityEngine;

public enum Control { Jugador, NPC }

public class Criaturas : MonoBehaviour
{
    public string nombre;          
    public int vidaMax = 100;
    public int ataque = 15;
    public int defensa = 5;

    [HideInInspector] public int vida;
    [HideInInspector] public bool defendiendo;
    [HideInInspector] public Control control;   // lo asigna el manager

    void Awake() { vida = vidaMax; }

    // Se llama automáticamente cuando el objeto aparece en escena
    void Start() { if (GestorCombate.Instance != null) GestorCombate.Instance.Registrar(this); }

    public void Atacar(Criaturas objetivo)
    {
        int daño = ataque;
        if (objetivo.defendiendo) daño = Mathf.Max(1, daño - objetivo.defensa * 2);
        objetivo.vida -= daño;
        objetivo.defendiendo = false;
    }

    public void Defender() { defendiendo = true; }
    public bool EstaViva() => vida > 0;
}