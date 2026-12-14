using UnityEngine;

public class CreadorDeOleadas : MonoBehaviour
{
    public GameObject[] prefabOleadas = new GameObject[9];
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CrearOleada();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void CrearOleada()
    {
        int numero = Random.Range(0, 9);
        Debug.Log(numero);
        Instantiate (prefabOleadas[numero]);
    }
}
