using System.Collections;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class GPSManager : MonoBehaviour
{
    public static GPSManager Instance;

    [Header("Simulación en el editor")]
    public bool simularEnEditor = true;
    public double latSimulada = 40.4168;
    public double lonSimulada = -3.7038;

    public double lat, lon;
    public bool listo;

    void Awake() { 
        Instance = this;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    IEnumerator Start()
    {
#if UNITY_EDITOR
        if (simularEnEditor) { listo = true; yield break; }
#endif
        while (!listo)
        {
#if UNITY_ANDROID
            // 1. Esperar al permiso
            if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                Permission.RequestUserPermission(Permission.FineLocation);
                while (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
                    yield return new WaitForSeconds(0.5f);
            }
#endif
            // 2. Esperar a que la ubicación del móvil esté encendida
            while (!Input.location.isEnabledByUser)
                yield return new WaitForSeconds(1f);

            // 3. Arrancar el GPS
            Input.location.Start(1f, 1f);
            int espera = 20;
            while (Input.location.status == LocationServiceStatus.Initializing && espera-- > 0)
                yield return new WaitForSeconds(1f);

            listo = Input.location.status == LocationServiceStatus.Running;

            // 4. Si falló, parar y volver a intentarlo
            if (!listo)
            {
                Input.location.Stop();
                yield return new WaitForSeconds(2f);
            }
        }
    }

    void Update()
    {
#if UNITY_EDITOR
        if (simularEnEditor) { lat = latSimulada; lon = lonSimulada; return; }
#endif
        if (listo)
        {
            lat = Input.location.lastData.latitude;
            lon = Input.location.lastData.longitude;
        }
    }

    // Distancia en metros entre dos coordenadas
    public static float Distancia(double lat1, double lon1, double lat2, double lon2)
    {
        double R = 6371000, dLat = (lat2 - lat1) * Mathf.Deg2Rad, dLon = (lon2 - lon1) * Mathf.Deg2Rad;
        double a = System.Math.Sin(dLat / 2) * System.Math.Sin(dLat / 2) +
                   System.Math.Cos(lat1 * Mathf.Deg2Rad) * System.Math.Cos(lat2 * Mathf.Deg2Rad) *
                   System.Math.Sin(dLon / 2) * System.Math.Sin(dLon / 2);
        return (float)(R * 2 * System.Math.Atan2(System.Math.Sqrt(a), System.Math.Sqrt(1 - a)));
    }

}