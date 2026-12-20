using UnityEngine;

public class Player : MonoBehaviour
{
    public int puntuacion = -100;
    public float tiempo = 0;
    public bool jugando = true;
    public GameObject panelGO;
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
        panelGO.SetActive(true);
    }
    public void PasarOleada()
    {
        puntuacion += 100;
    }


}
