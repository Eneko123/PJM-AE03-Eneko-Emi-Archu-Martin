using UnityEngine;

public class Player : MonoBehaviour
{
    public int puntuacion = 0;
    public float tiempo = 0;
    public bool jugando = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created



    void Update()
    {
        if (jugando)
        { 
        tiempo += Time.deltaTime;
        }
    }
    public void Perder()
            {
        //perder
        Debug.Log("Perder");
        jugando = false;
    }
    public void PasarOleada()
    {
        puntuacion = +100;
    }


}
