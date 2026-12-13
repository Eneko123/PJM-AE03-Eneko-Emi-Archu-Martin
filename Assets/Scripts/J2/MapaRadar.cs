using UnityEngine;
using UnityEngine.UI;

public class MapaRadar : MonoBehaviour
{
    public RectTransform[] sitios = new RectTransform[3];
    public RectTransform[] flechas = new RectTransform[3];
    public float pixelesPorMetro = 1.5f;

    public Color colorPendiente = new Color(1f, 0.9f, 0f, 0.5f);
    public Color colorHecho = new Color(0.2f, 1f, 0.2f, 0.5f);

    Image[] imagenes = new Image[3];
    float mitad;

    void Start()
    {
        mitad = ((RectTransform)transform).rect.width / 2f;
        for (int i = 0; i < 3; i++)
            imagenes[i] = sitios[i].GetComponent(typeof(Image)) as Image;
    }

    void Update()
    {
        var gm = GameManagerGPS.Instance;
        var gps = GPSManager.Instance;
        var s = SitiosGPS.Instance;

        for (int i = 0; i < 3; i++)
        {
            bool visible = gm.jugando;
            sitios[i].gameObject.SetActive(visible);
            flechas[i].gameObject.SetActive(visible && !gm.SitioCompletado(i));
            if (!visible) continue;

            // Desplazamiento en metros (x = este, y = norte)
            float norte = (float)((s.latSitio[i] - gps.lat) * 111320.0);
            float este = (float)((s.lonSitio[i] - gps.lon) * 111320.0 * System.Math.Cos(gps.lat * Mathf.Deg2Rad));
            Vector2 offset = new Vector2(este, norte) * pixelesPorMetro;

            // Círculo amarillo con el radio real del sitio
            sitios[i].anchoredPosition = offset;
            float diametro = s.radioSitio * 2f * pixelesPorMetro;
            sitios[i].sizeDelta = new Vector2(diametro, diametro);
            imagenes[i].color = gm.SitioCompletado(i) ? colorHecho : colorPendiente;

            // Flecha desde el jugador hacia el sitio (se corta en el borde)
            float angulo = Mathf.Atan2(este, norte) * Mathf.Rad2Deg;
            flechas[i].localRotation = Quaternion.Euler(0, 0, -angulo);
            flechas[i].sizeDelta = new Vector2(8f, Mathf.Min(offset.magnitude, mitad));
        }
    }
}