using UnityEngine;
using UnityEngine.UI;
using TMPro;
using TMPro.EditorUtilities;

public class CanvasJuegoAR : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] GameObject m_inicio;
    [SerializeField] GameObject m_camera;
    [SerializeField] GameObject m_asegurador;
    [SerializeField] GameObject m_game;
    [SerializeField] GameObject m_pausa;
    [SerializeField] GameObject m_vicyder;

    [Header("Objetos del menu")]
    [SerializeField] TMP_Text t_vicyder;
    [SerializeField] TMP_Text t_mensaje;

    void Start() {  AbrirMI(); }

    public void ActualizarMensaje() { }
    public void ActualizarVicyDer() { }
    public void ReinicioyLimpieza() { }


    /// <summary>
    /// Contol de menus
    /// </summary>

    public void AbrirMI()
    { 
        m_inicio.SetActive(true);
        m_camera.SetActive(false);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(false);
    }

    public void AbrirMC()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(true);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(false);
    }
    public void AbrirMA()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(false);
        m_asegurador.SetActive(true);
        m_game.SetActive(false);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(false);
    }
    public void AbrirMG()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(false);
        m_asegurador.SetActive(false);
        m_game.SetActive(true);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(false);
    }
    public void AbrirMP()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(false);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(true);
        m_vicyder.SetActive(false);
    }
    public void AbrirMV()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(false);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(true);
    }
}
