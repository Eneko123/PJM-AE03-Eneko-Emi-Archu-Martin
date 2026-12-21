using CesiumForUnity;
using UnityEngine;
using TMPro;
public class MapaCesium : MonoBehaviour
{

    public CesiumGeoreference georeference;
    public TMP_Text textoCoordenadas;
    public float segundosEntreActualizaciones = 1f;

    public double latPrueba = 40.4168;
    public double lonPrueba = -3.7038;
    public double altPrueba = 700;

    float temporizador;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        temporizador -= Time.deltaTime;
        if (temporizador >= 0f) return;
        temporizador = segundosEntreActualizaciones;
        Centrar();
    }

    public void Centrar()
    {
        if (georeference == null) return;

        double lat, lon, alt;

        if (Input.location.status == LocationServiceStatus.Running)
        {
            LocationInfo d = Input.location.lastData;
            lat = d.latitude; lon = d.longitude; alt = d.altitude;
        }
        else
        {
#if UNITY_EDITOR
            lat = latPrueba; lon = lonPrueba; alt = altPrueba;
#else
        if (textoCoordenadas != null) textoCoordenadas.text = "Esperando GPS...";
        return;
#endif
        }

        georeference.SetOriginLongitudeLatitudeHeight(lon, lat, alt);

        if (textoCoordenadas != null)
            textoCoordenadas.text = $"Lat: {lat:F6}\nLon: {lon:F6}\nAlt: {alt:F0} m";
    }
}
