
using UnityEngine;

public class CreadorDeOleadas : MonoBehaviour
{
    public GameObject[] prefabOleadas = new GameObject[9];

    public int enemigosVivos;
    public SlingShotMouse slingShotMouse;
    public Player player;

    void Start()
    {
        CrearOleada();
    }

    public void CrearOleada()
    {
        player.PasarOleada();
        int numero = Random.Range(0, prefabOleadas.Length);

        GameObject oleada = Instantiate(prefabOleadas[numero], Vector3.zero, Quaternion.identity);

        // Cuenta los enemigos que contiene la oleada
        enemigosVivos = oleada.transform.childCount;

        Debug.Log("Enemigos de la oleada: " + enemigosVivos);

        if (enemigosVivos == 0)
        {
            Debug.LogWarning("La oleada no tiene enemigos con el script Enemigo.");
        }
    }

    public void EnemigoMuerto()
    {
        enemigosVivos--;

        Debug.Log("Enemigos restantes: " + enemigosVivos);

        if (enemigosVivos <= 0)
        {
            Debug.Log("¡Oleada completada!");
            CrearOleada();
            slingShotMouse.ObtenerMunicion();
        }
    }
}
