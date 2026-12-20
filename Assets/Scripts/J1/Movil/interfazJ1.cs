
using UnityEngine;
using TMPro;

public class InterfazJuego : MonoBehaviour
{
    public SlingShotMouse municion;
    public CreadorDeOleadas creadorDeOleadas;
    public TMP_Text textoMunicion;
    public TMP_Text textoPuntuacion;
    public TMP_Text textoEnemigosRestantes;

    public Player player;

    void Update()
    {
        if (municion == null || textoMunicion == null)
            return;

        textoMunicion.text =
            "Tornillos: " + municion.ObtenerTornillosRestantes() +
            "\nAgujas: " + municion.ObtenerAgujasRestantes() +
            "\nCrucifijos: " + municion.ObtenerCrucifijosRestantes();
        textoPuntuacion.text = "Puntuación: " + player.puntuacion;
        textoEnemigosRestantes.text = "Enemigos restantes: " + creadorDeOleadas.enemigosVivos;
    }
}
