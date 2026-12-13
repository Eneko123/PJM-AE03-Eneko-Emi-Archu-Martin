using UnityEngine;

public class SitiosGPS : MonoBehaviour
{
    public static SitiosGPS Instance;

    public float distanciaR = 100f;      // jugador -> cada sitio
    public float radioSitio = 20f;       // dentro = salen preguntas
    public float distanciaAbandono = 40f; // fuera = pierde el sitio
    public PanelPregunta panel;

    public double[] latSitio = new double[3];
    public double[] lonSitio = new double[3];
    public float[] distancia = new float[3];
    bool activos;

    void Awake() { Instance = this; }

    public void CrearSitios()
    {
        double lat0 = GPSManager.Instance.lat, lon0 = GPSManager.Instance.lon;
        float giro = Random.Range(0f, 360f);
        for (int i = 0; i < 3; i++)
        {
            float ang = (giro + i * 120f) * Mathf.Deg2Rad;
            latSitio[i] = lat0 + distanciaR * Mathf.Cos(ang) / 111320.0;
            lonSitio[i] = lon0 + distanciaR * Mathf.Sin(ang) / (111320.0 * System.Math.Cos(lat0 * Mathf.Deg2Rad));
        }
        activos = true;
    }

    void Update()
    {
        if (!activos || !GameManagerGPS.Instance.jugando) return;
        var gps = GPSManager.Instance;

        for (int i = 0; i < 3; i++)
        {
            distancia[i] = GPSManager.Distancia(gps.lat, gps.lon, latSitio[i], lonSitio[i]);
            if (GameManagerGPS.Instance.SitioCompletado(i)) continue;

            if (panel.SitioActual == i && distancia[i] > distanciaAbandono)
            {
                GameManagerGPS.Instance.AbandonarSitio(i);
                panel.Cerrar();
            }
            else if (panel.SitioActual == -1 && distancia[i] <= radioSitio)
            {
                panel.Abrir(i);
            }
        }
    }
}