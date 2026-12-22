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
    public float separacion = 0.03f;
    [Tooltip("Distancia extra hacia delante, en metros")]
    public float distanciaDelante = 0.02f;

    private ARTrackedImageManager manager;
    private Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
    private Dictionary<string, GameObject> instancias = new Dictionary<string, GameObject>();

    public static ImagenAObjeto Instance;
    bool bloqueado;
    int cartasescena;
    public float offsetY = 140f;
    HashSet<string> imagenesBloqueadas = new HashSet<string>();

    void Awake()
    {
        Instance = this;
        manager = GetComponent<ARTrackedImageManager>();
        foreach (var par in pares)
            prefabs[par.nombreImagen] = par.prefab;
    }
    void OnEnable() { manager.trackablesChanged.AddListener(OnImagenesCambiaron); }
    void OnDisable() { manager.trackablesChanged.RemoveListener(OnImagenesCambiaron); }

    public void LimpiarTodo()
    {
        foreach (var o in instancias.Values)
            if (o != null) Destroy(o);
        instancias.Clear();
        bloqueado = true;
    }

    public void Desbloquear() { bloqueado = false; }


    void OnImagenesCambiaron(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var imagen in args.added) Actualizar(imagen);
        foreach (var imagen in args.updated) Actualizar(imagen);
        ComprobarCartas();
    }

    void Actualizar(ARTrackedImage imagen)
    {
        if (bloqueado) return;
        string nombre = imagen.referenceImage.name;
        if (string.IsNullOrEmpty(nombre) || !prefabs.ContainsKey(nombre)) return;

        if (!instancias.TryGetValue(nombre, out GameObject obj) || obj == null)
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
                rot = Quaternion.LookRotation(haciaCamara) * Quaternion.Euler(0f, offsetY, 0f);
            obj.transform.rotation = rot;
        }
        obj.transform.rotation = rot;

        obj.transform.position = PosicionDelante(imagen, obj);
    }

    float RadioDe(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return 0.05f;

        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b.extents.magnitude;
    }

    void ComprobarCartas()
    {
        if (bloqueado) return;

        int visibles = 0;
        foreach (var o in instancias.Values)
            if (o != null && o.activeSelf) visibles++;

        if (visibles > 2)
        {

            GestorCombate.Instance.uijuegogeneral.nummensaje = 2;
            GestorCombate.Instance.uijuegogeneral.AbrirMP(); 
        }
        if (visibles < cartasescena)
        {
            if (!GestorCombate.Instance.uijuegogeneral.combate) return;
            else
            {
                GestorCombate.Instance.uijuegogeneral.nummensaje = 0;
                GestorCombate.Instance.uijuegogeneral.AbrirMP();
            }
        }

        cartasescena = visibles;
    }

    Vector3 PosicionDelante(ARTrackedImage imagen, GameObject obj)
    {
        Transform t = imagen.transform;
        float radio = RadioDe(obj);

        // Dirección sobre el plano de la carta que apunta hacia el jugador
        Vector3 delante = t.forward;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 haciaCam = Vector3.ProjectOnPlane(cam.transform.position - t.position, t.up);
            if (haciaCam.sqrMagnitude > 0.0001f)
                delante = haciaCam.normalized;
        }

        // Medio alto de la carta + radio del objeto, para que no se solape con ella
        float mitadCarta = imagen.size.y * 0.5f;
        Vector3 pos = t.position + delante * (mitadCarta + radio + distanciaDelante);

        // Apoyado sobre la superficie en lugar de flotando
        pos += t.up * (radio * 0.5f + separacion);
        return pos;
    }
}