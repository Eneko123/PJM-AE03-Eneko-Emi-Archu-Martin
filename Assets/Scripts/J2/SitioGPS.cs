using UnityEngine;

public class SitiosGPS : MonoBehaviour
{
    public static SitiosGPS Instance;

    public float distanciaR = 100f;        // jugador -> cada sitio
    public float radioSitio = 20f;         // dentro = salen preguntas
    public float distanciaAbandono = 40f;  // fuera = pierde el sitio
    public float segundosFuera = 5f;       // margen antes de cerrar
    public PanelPregunta panel;

    public double[] latSitio = new double[3];
    public double[] lonSitio = new double[3];
    public float[] distancia = new float[3];

    bool activos;
    int sitioAbierto = -1;
    float tiempoFuera;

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
        sitioAbierto = -1;
        activos = true;
    }

    void Update()
    {
        if (!activos || !GameManagerGPS.Instance.jugando) return;
        var gps = GPSManager.Instance;
        if (!gps.listo || (gps.lat == 0 && gps.lon == 0)) return; // sin señal: no tocar nada

        for (int i = 0; i < 3; i++)
            distancia[i] = GPSManager.Distancia(gps.lat, gps.lon, latSitio[i], lonSitio[i]);

        // Hay un sitio abierto
        if (sitioAbierto != -1)
        {
            if (GameManagerGPS.Instance.SitioCompletado(sitioAbierto))
            {
                sitioAbierto = -1;   // terminado: el panel se cierra solo
                return;
            }

            if (distancia[sitioAbierto] > distanciaAbandono)
            {
                tiempoFuera += Time.deltaTime;
                if (tiempoFuera >= segundosFuera)
                {
                    GameManagerGPS.Instance.AbandonarSitio(sitioAbierto);
                    panel.Cerrar();
                    sitioAbierto = -1;
                }
            }
            else tiempoFuera = 0f;
            return; // con uno abierto no se abre otro
        }

        // Ninguno abierto: ¿estoy dentro de alguno?
        for (int i = 0; i < 3; i++)
        {
            if (GameManagerGPS.Instance.SitioCompletado(i)) continue;
            if (distancia[i] <= radioSitio)
            {
                sitioAbierto = i;
                tiempoFuera = 0f;
                panel.Abrir(i);
                break;
            }
        }
    }
}