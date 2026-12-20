using UnityEngine;
using System.Collections;

public enum Control { Jugador, NPC }

public class Criaturas : MonoBehaviour
{
    [Header("Datos cada bestia")]
    public string nombre;          
    public int vidaMax = 100;
    public int ataque = 15;
    public int defensa = 5;

    [Header("Combate")]
    [HideInInspector] public int vida;
    [HideInInspector] public bool defendiendo;
    [HideInInspector] public Control control;   // lo asigna el manager

    [Header("Efecto de golpe")]
    public Color colorGolpe = Color.red;
    public float duracionBrillo = 0.25f;

    Renderer[] renderers;
    Color[] coloresOriginales;
    Coroutine brillo;


    void Awake() 
    {
        vida = vidaMax;
        renderers = GetComponentsInChildren<Renderer>();
        coloresOriginales = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            coloresOriginales[i] = renderers[i].material.color;
    }

    void Start() { if (GestorCombate.Instance != null) GestorCombate.Instance.Registrar(this); }

    public void Atacar(Criaturas objetivo)
    {
        int daño = ataque;
        if (objetivo.defendiendo) daño = Mathf.Max(1, daño - objetivo.defensa * 2);
        objetivo.vida -= daño;
        objetivo.defendiendo = false;
        objetivo.Brillar();
    }

    public void Defender() { defendiendo = true; }
    public bool EstaViva() => vida > 0;

    public void Brillar()
    {
        if (brillo != null) StopCoroutine(brillo);
        brillo = StartCoroutine(BrilloCoroutine());
    }

    IEnumerator BrilloCoroutine()
    {
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].material.color = colorGolpe;

        yield return new WaitForSeconds(duracionBrillo);

        for (int i = 0; i < renderers.Length; i++)
            renderers[i].material.color = coloresOriginales[i];
        brillo = null;
    }
}