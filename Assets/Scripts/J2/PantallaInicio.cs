using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PantallaInicio : MonoBehaviour
{
    public Button botonJugar;
    public TextMeshProUGUI textoAviso;   // ahora muestra "Jugador: ..."
    public TextMeshProUGUI textoGPS;
    public GameObject panelMapa;
    string nombre;

    void Start()
    {
        var gm = GameManager.instance;
        nombre = (gm != null && gm.HasPlayerName) ? gm.playerName : "Invitado";
        textoAviso.text = $"Jugador: {nombre}";
        botonJugar.onClick.AddListener(Jugar);
    }

    void Update()
    {
        bool gps = GPSManager.Instance.listo;
        botonJugar.interactable = gps;      // solo espera al GPS
        textoGPS.text = gps ? "" : "Buscando GPS...";
    }

    void Jugar()
    {
        GameManagerGPS.Instance.EmpezarPartida(nombre);
        SitiosGPS.Instance.CrearSitios();
        panelMapa.SetActive(true);
        gameObject.SetActive(false);
    }
}