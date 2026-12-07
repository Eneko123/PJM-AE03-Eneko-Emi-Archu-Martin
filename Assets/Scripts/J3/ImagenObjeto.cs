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
        public string nombreImagen;   // debe coincidir con el nombre en la biblioteca
        public GameObject prefab;
    }

    public Par[] pares;

    private ARTrackedImageManager manager;
    private Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
    private Dictionary<string, GameObject> instancias = new Dictionary<string, GameObject>();

    void Awake()
    {
        manager = GetComponent<ARTrackedImageManager>();

        foreach (var par in pares)
            prefabs[par.nombreImagen] = par.prefab;
    }

    void OnEnable()
    {
        manager.trackablesChanged.AddListener(OnImagenesCambiaron);
    }

    void OnDisable()
    {
        manager.trackablesChanged.RemoveListener(OnImagenesCambiaron);
    }

    void OnImagenesCambiaron(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var imagen in args.added)
            Actualizar(imagen);

        foreach (var imagen in args.updated)
            Actualizar(imagen);
    }

    void Actualizar(ARTrackedImage imagen)
    {
        string nombre = imagen.referenceImage.name;

        // Protección: si el nombre es null o vacío, salimos
        if (string.IsNullOrEmpty(nombre)) return;

        // Si esta imagen no tiene prefab asignado, la ignoramos
        if (!prefabs.ContainsKey(nombre)) return;

        // Crear el objeto solo la primera vez que se detecta
        if (!instancias.ContainsKey(nombre))
        {
            GameObject nuevo = Instantiate(prefabs[nombre], imagen.transform);
            nuevo.transform.localPosition = Vector3.zero;
            nuevo.transform.localRotation = Quaternion.identity;
            instancias[nombre] = nuevo;
        }

        // Mostrar solo mientras la imagen se esté viendo
        bool visible = imagen.trackingState == TrackingState.Tracking;
        instancias[nombre].SetActive(visible);
    }
}