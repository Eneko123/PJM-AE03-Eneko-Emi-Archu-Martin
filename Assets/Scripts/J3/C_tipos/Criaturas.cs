using System;
using UnityEditor.UI;
using UnityEngine;

public class Criaturas : MonoBehaviour
{
    public string nombre = "Kitty beast";
    public int vida = 100;
    public int ataque = 20;
    public int defensa = 10;


    public bool enemigo;
    private GameObject comportamiento_jug;
    private GameObject comportamiento_npc;

    private void Start()
    {
        if (enemigo) { comportamiento_jug.SetActive(false); comportamiento_npc.SetActive(true); }
        else comportamiento_jug.SetActive(true); comportamiento_npc.SetActive(false);
    }

    public bool EstaVivo => vida > 0;

    // Calcula y aplica el daño recibido. Devuelve el daño real.
    public int RecibirAtaque(int ataqueEnemigo)
    {
        int dano = Mathf.Max(0, ataqueEnemigo - defensa);
        vida = Mathf.Max(0, vida - dano);
        return dano;
    }
}
