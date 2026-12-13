using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PantallaInicio : MonoBehaviour
{
    public TMP_InputField inputNombre;
    public Button botonJugar;
    public TextMeshProUGUI textoAviso;
    public TextMeshProUGUI textoGPS;
    bool nombreValido;

    void Start()
    {
        nombreValido = false;
        textoAviso.text = "";
        inputNombre.onValueChanged.AddListener(ComprobarNombre);
        botonJugar.onClick.AddListener(Jugar);
    }

    void Update()
    {
        bool gps = GPSManager.Instance.listo;
        botonJugar.interactable = nombreValido && gps;
        textoGPS.text = gps ? "" : "Buscando GPS...";
    }

    void ComprobarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            nombreValido = false;
            textoAviso.text = "";
        }
        else if (!RankingGPS.NombreDisponible(nombre))
        {
            nombreValido = false;
            textoAviso.text = "Ese nombre ya está en el ranking";
        }
        else
        {
            nombreValido = true;
            textoAviso.text = "";
        }
    }

    void Jugar()
    {
        GameManagerGPS.Instance.EmpezarPartida(inputNombre.text.Trim());
        SitiosGPS.Instance.CrearSitios();
        gameObject.SetActive(false); // oculta el panel de inicio
    }
}