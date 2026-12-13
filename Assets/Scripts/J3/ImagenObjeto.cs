using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ImagenAObjeto : MonoBehaviour
{
    [System.Serializable]
    public struct Par
    {
        public string nombreImagen;
        public GameObject prefab;
    }

    public Par[] pares;

    [Tooltip("Tamaño del objeto respecto al ancho de la imagen")]
    public float escalaRelativa = 0.6f;
    [Tooltip("Separación extra (metros) para no tocar la imagen")]
    public float separacion = 0.02f;

    private ARTrackedImageManager manager;
    private Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
    private Dictionary<string, GameObject> instancias = new Dictionary<string, GameObject>();

    void Awake()
    {
        manager = GetComponent<ARTrackedImageManager>();
        foreach (var par in pares)
            prefabs[par.nombreImagen] = par.prefab;
    }

    void OnEnable() { manager.trackablesChanged.AddListener(OnImagenesCambiaron); }
    void OnDisable() { manager.trackablesChanged.RemoveListener(OnImagenesCambiaron); }

    void OnImagenesCambiaron(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var imagen in args.added) Actualizar(imagen);
        foreach (var imagen in args.updated) Actualizar(imagen);
    }

    void Actualizar(ARTrackedImage imagen)
    {
        string nombre = imagen.referenceImage.name;
        if (string.IsNullOrEmpty(nombre) || !prefabs.ContainsKey(nombre)) return;

        // Crear solo la primera vez, SIN padre
        if (!instancias.TryGetValue(nombre, out GameObject obj))
        {
            obj = Instantiate(prefabs[nombre]);
            float ancho = imagen.size.x > 0f ? imagen.size.x : 0.1f;
            obj.transform.localScale = prefabs[nombre].transform.localScale * ancho * escalaRelativa;
            instancias[nombre] = obj;
        }

        bool visible = imagen.trackingState == TrackingState.Tracking;
        obj.SetActive(visible);
        if (!visible) return;

        Transform t = imagen.transform;

        Camera cam = Camera.main;
        Quaternion rot = Quaternion.identity;
        if (cam != null)
        {
            Vector3 haciaCamara = cam.transform.position - t.position;
            haciaCamara.y = 0f;
            if (haciaCamara.sqrMagnitude > 0.0001f)
                rot = Quaternion.LookRotation(haciaCamara);
        }
        obj.transform.rotation = rot;

        float radio = RadioDe(obj);
        obj.transform.position = t.position + t.up * (radio + separacion);
    }

    float RadioDe(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return 0.05f;

        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b.extents.magnitude;
    }
}