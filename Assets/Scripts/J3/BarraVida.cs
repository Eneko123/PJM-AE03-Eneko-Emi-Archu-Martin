using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    public Criaturas criatura;
    public Image relleno;

    public Color colorJugador = Color.green;
    public Color colorNPC = Color.orange;

    Control controlAnterior;
    bool colorAsignado;

    void Update()
    {
        if (criatura == null || relleno == null) return;

        relleno.fillAmount = (float)criatura.vida / criatura.vidaMax;

        if (!colorAsignado || criatura.control != controlAnterior)
        {
            AplicarColor();
            controlAnterior = criatura.control;
            colorAsignado = true;
        }
    }

    void AplicarColor()
    {
        relleno.color = criatura.control == Control.Jugador ? colorJugador : colorNPC;
    }

    void LateUpdate()
    {
        if (Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;
    }
}