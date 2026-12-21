using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    [SerializeField] Button b_reiniciogame;
    [SerializeField] Button b_reiniciovicder;
    public bool aplicacionEnSegundoPlano;
    public bool combate;
    public bool vicder;
    public int nummensaje;

    void Start() {  AbrirMI(); }

    public void ActualizarMensajeAdvertencia() 
    {
        switch(nummensaje)
        {
            case 0:
                t_mensaje.text = "Has quitado la imagen de una de las bestias.";
                break;
            case 1:
                t_mensaje.text = "Has dejado el juego en segundo plano vuelve.";
                break;
            case 2:
                t_mensaje.text = "Hay demasiadas bestias, por favor quita una de ella para empezar el combate.";
                break;
            case 3:
                t_mensaje.text = "Vuelve a enfocar los Qr o cambia los Qr";
                break;
        }
    }
    public void ActualizarVicyDer() 
    {
        if (vicder) { t_vicyder.text = "¡¡Has Ganado, vuelve a luchar con tu bestia favorita!!"; }
        else t_vicyder.text = "¡¡Has Perdido, vuelve a intentarlo con otra bestia o otra partida!!";
    }

    public void BotonReinicio()
    {
        GestorCombate.Instance.Reiniciar();
        AbrirMP();                         
        StartCoroutine(ReinicioyLimpieza());
    }

    public IEnumerator ReinicioyLimpieza() 
    {
        b_reiniciogame.interactable = false;
        yield return new WaitForSecondsRealtime(3f);
        ImagenAObjeto.Instance.Desbloquear();
        b_reiniciogame.interactable = true;
    }

    //interfaz
#if UNITY_STANDALONE
    private void OnApplicationFocus(bool tieneFoco)
    {
        if (!tieneFoco)
        {
            aplicacionEnSegundoPlano = true;
            nummensaje = 1;
            AbrirMP();
        }
        else
        {
            aplicacionEnSegundoPlano = false;
        }
    }
#elif UNITY_ANDROID
    private void OnApplicationPause(bool pausada)
    {
        aplicacionEnSegundoPlano = pausada;

        if (pausada)
        {
            nummensaje = 1;
            AbrirMP();
        }
        else { return; }
    }
#endif


    /// <summary>
    /// Contol de menus
    /// </summary>
    
    public void VolverMain()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void AbrirMI()
    { 
        m_inicio.SetActive(true);
        m_camera.SetActive(false);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(false);

        //Time.timeScale = 0f;
        GestorCombate.Instance.ReiniciarEstadisticas();
    }

    public void AbrirMC()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(true);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(false);

        //Time.timeScale = 1f;
        combate = false;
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

        combate = true;
        Time.timeScale = 1f;
    }
    public void AbrirMP()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(false);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(true);
        m_vicyder.SetActive(false);

        //Time.timeScale = 0f;
        ActualizarMensajeAdvertencia();
    }
    public void AbrirMV()
    {
        m_inicio.SetActive(false);
        m_camera.SetActive(false);
        m_asegurador.SetActive(false);
        m_game.SetActive(false);
        m_pausa.SetActive(false);
        m_vicyder.SetActive(true);

        ActualizarVicyDer();
    }
}
