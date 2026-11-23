
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(LineRenderer))]
public class SlingShotMouse : MonoBehaviour
{
    [Header("Prefab y lanzamiento")]
    public Rigidbody2D prefabProyectil;
    public Transform puntoLanzamiento;
    public float fuerza = 8f;
    public float distanciaMaxima = 2f;

    [Header("Trayectoria")]
    public int puntosTrayectoria = 30;
    public float tiempoEntrePuntos = 0.08f;

    [Header("Siguiente proyectil")]
    public float tiempoParaSiguiente = 1.5f;

    private Rigidbody2D proyectilActual;
    private Camera camara;
    private LineRenderer linea;
    private Vector2 posicionInicial;
    private bool arrastrando;
    private bool lanzado;
    private bool esperandoSiguiente;

    void Start()
    {
        camara = Camera.main;
        linea = GetComponent<LineRenderer>();

        linea.useWorldSpace = true;
        linea.positionCount = 0;
        linea.startWidth = 0.04f;
        linea.endWidth = 0.02f;

        if (prefabProyectil == null || puntoLanzamiento == null)
        {
            Debug.LogError("Asigna el prefab y el punto de lanzamiento.");
            enabled = false;
            return;
        }

        posicionInicial = puntoLanzamiento.position;
        CrearProyectil();
    }

    void Update()
    {
        if (proyectilActual == null || lanzado || esperandoSiguiente)
            return;

        Vector3 mouse = camara.ScreenToWorldPoint(Input.mousePosition);
        Vector2 mouseMundo = new Vector2(mouse.x, mouse.y);

        if (Input.GetMouseButtonDown(0))
        {
            if (Vector2.Distance(mouseMundo, proyectilActual.position) < 0.7f)
                arrastrando = true;
        }

        if (arrastrando && Input.GetMouseButton(0))
        {
            Vector2 desplazamiento = mouseMundo - posicionInicial;

            if (desplazamiento.magnitude > distanciaMaxima)
                desplazamiento = desplazamiento.normalized * distanciaMaxima;

            proyectilActual.position = posicionInicial + desplazamiento;
            DibujarTrayectoria();
        }

        if (arrastrando && Input.GetMouseButtonUp(0))
        {
            arrastrando = false;
            lanzado = true;
            linea.positionCount = 0;

            Vector2 velocidad =
                (posicionInicial - proyectilActual.position) * fuerza;

            proyectilActual.bodyType = RigidbodyType2D.Dynamic;
            proyectilActual.gravityScale = 1f;
            proyectilActual.linearVelocity = velocidad;

            StartCoroutine(CrearSiguienteProyectil());
        }

        Vector2 direccion = (Vector2)puntoLanzamiento.position
                  - proyectilActual.position;

        if (direccion.sqrMagnitude > 0.001f)
        {
            float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

            proyectilActual.transform.rotation =
                Quaternion.Euler(0f, 0f, angulo + 90);
        }
    }


    void FixedUpdate()
    {
        if (proyectilActual == null || arrastrando)
            return;

        if (proyectilActual.bodyType != RigidbodyType2D.Dynamic)
            return;

        Vector2 velocidad = proyectilActual.linearVelocity;

        if (velocidad.sqrMagnitude < 0.01f)
            return;

        // Dirección real del movimiento, entre -180 y 180 grados.
        float anguloMovimiento =
            Mathf.Atan2(velocidad.y, velocidad.x) * Mathf.Rad2Deg;

        // Ajuste: el sprite apunta hacia abajo cuando Z = 0.
        float anguloObjetivo = anguloMovimiento + 90f;

        // Girar directamente al ángulo necesario.
        proyectilActual.MoveRotation(anguloObjetivo);
    }



    void CrearProyectil()
    {
        proyectilActual = Instantiate(
            prefabProyectil,
            posicionInicial,
            Quaternion.identity
        );



        proyectilActual.bodyType = RigidbodyType2D.Kinematic;
        proyectilActual.gravityScale = 0f;
        proyectilActual.linearVelocity = Vector2.zero;
        proyectilActual.angularVelocity = 0f;
    }

    IEnumerator CrearSiguienteProyectil()
    {
        esperandoSiguiente = true;

        yield return new WaitForSeconds(tiempoParaSiguiente);

        CrearProyectil();

        lanzado = false;
        esperandoSiguiente = false;
    }

    void DibujarTrayectoria()
    {
        if (linea == null || proyectilActual == null || puntoLanzamiento == null)
            return;

        int puntos = 15;
        float intervalo = 0.08f;

        Vector2 posicion = proyectilActual.position;

        Vector2 velocidadInicial =
            ((Vector2)puntoLanzamiento.position - posicion) * fuerza;

        linea.positionCount = puntos;

        for (int i = 0; i < puntos; i++)
        {
            float t = i * intervalo;

            Vector2 punto = posicion
                + velocidadInicial * t
                + 0.5f * Physics2D.gravity * t * t;

            linea.SetPosition(i, new Vector3(punto.x, punto.y, 0f));
        }

        Gradient gradiente = new Gradient();

        gradiente.SetKeys(
            new GradientColorKey[]
            {
            new GradientColorKey(Color.white, 0f),
            new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[]
            {
            new GradientAlphaKey(1f, 0f),
            new GradientAlphaKey(0f, 1f)
            }
        );

        linea.colorGradient = gradiente;
    }







}
