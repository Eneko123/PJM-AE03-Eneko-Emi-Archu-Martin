
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(LineRenderer))]
public class SlingShotMouse : MonoBehaviour
{
    [Header("Prefab y lanzamiento")]
    public Rigidbody2D prefabProyectil;
    public Rigidbody2D prefabTornillo;
    public Rigidbody2D prefabAguja;
    public Rigidbody2D prefabCrucifijo;

    [Tooltip("1: Tornillo, 2: Aguja, 3: Crucifijo")]
    public int tipoProyectil = 1;

    public Transform puntoLanzamiento;
    public float fuerza = 8f;
    public float distanciaMaxima = 2f;

    [Header("Munición")]
    public int cantidadTornillos = 10;
    public int cantidadAgujas = 10;
    public int cantidadCrucifijos = 10;

    private int tornillosRestantes;
    private int agujasRestantes;
    private int crucifijosRestantes;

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

    private Coroutine corrutinaSiguiente;

    void Start()
    {
        camara = Camera.main;
        linea = GetComponent<LineRenderer>();

        linea.useWorldSpace = true;
        linea.positionCount = 0;
        linea.startWidth = 0.04f;
        linea.endWidth = 0.02f;

        // Inicializar munición.
        tornillosRestantes = Mathf.Max(0, cantidadTornillos);
        agujasRestantes = Mathf.Max(0, cantidadAgujas);
        crucifijosRestantes = Mathf.Max(0, cantidadCrucifijos);

        if (puntoLanzamiento == null)
        {
            Debug.LogError("Asigna el punto de lanzamiento.");
            enabled = false;
            return;
        }

        if (camara == null)
        {
            Debug.LogError("No se encuentra la cámara principal.");
            enabled = false;
            return;
        }

        posicionInicial = puntoLanzamiento.position;

        // Seleccionar el primer tipo con munición.
        if (MunicionRestante(tipoProyectil) <= 0)
        {
            if (!SeleccionarSiguienteDisponible())
            {
                Debug.Log("¡No hay munición inicial!");
                enabled = false;
                return;
            }
        }
        else
        {
            ActualizarPrefab();
        }

        CrearProyectil();
    }

    void Update()
    {
        if (proyectilActual == null || lanzado || esperandoSiguiente)
            return;

        Vector3 mouse = camara.ScreenToWorldPoint(
            Input.mousePosition
        );

        Vector2 mouseMundo = new Vector2(mouse.x, mouse.y);

        if (Input.GetMouseButtonDown(0))
        {
            if (Vector2.Distance(
                mouseMundo,
                proyectilActual.position
            ) < 0.7f)
            {
                arrastrando = true;
            }
        }

        if (arrastrando && Input.GetMouseButton(0))
        {
            Vector2 desplazamiento =
                mouseMundo - posicionInicial;

            if (desplazamiento.magnitude > distanciaMaxima)
            {
                desplazamiento =
                    desplazamiento.normalized * distanciaMaxima;
            }

            proyectilActual.position =
                posicionInicial + desplazamiento;

            DibujarTrayectoria();
        }

        if (arrastrando && Input.GetMouseButtonUp(0))
        {
            arrastrando = false;

            // Evitar lanzar sin munición.
            if (MunicionRestante(tipoProyectil) <= 0)
            {
                Debug.Log("Este proyectil está agotado.");
                proyectilActual.position = posicionInicial;
                linea.positionCount = 0;
                return;
            }

            lanzado = true;
            linea.positionCount = 0;

            // Descontar una unidad por disparo.
            GastarMunicion();

            Vector2 velocidad =
                (posicionInicial - proyectilActual.position)
                * fuerza;

            proyectilActual.bodyType =
                RigidbodyType2D.Dynamic;

            proyectilActual.gravityScale = 1f;
            proyectilActual.linearVelocity = velocidad;

            Destroy(proyectilActual.gameObject, 3f);

            corrutinaSiguiente =
                StartCoroutine(CrearSiguienteProyectil());
        }

        if (arrastrando && proyectilActual != null)
        {
            Vector2 direccion =
                (Vector2)puntoLanzamiento.position
                - proyectilActual.position;

            if (direccion.sqrMagnitude > 0.001f)
            {
                float angulo = Mathf.Atan2(
                    direccion.y,
                    direccion.x
                ) * Mathf.Rad2Deg;

                proyectilActual.transform.rotation =
                    Quaternion.Euler(0f, 0f, angulo + 90f);
            }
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

        float anguloMovimiento = Mathf.Atan2(
            velocidad.y,
            velocidad.x
        ) * Mathf.Rad2Deg;

        float anguloObjetivo = anguloMovimiento + 90f;

        proyectilActual.MoveRotation(anguloObjetivo);
    }

    void CrearProyectil()
    {
        if (prefabProyectil == null)
        {
            Debug.LogError(
                "No hay prefab asignado para este proyectil."
            );
            return;
        }

        proyectilActual = Instantiate(
            prefabProyectil,
            posicionInicial,
            Quaternion.identity
        );

        proyectilActual.bodyType =
            RigidbodyType2D.Kinematic;

        proyectilActual.gravityScale = 0f;
        proyectilActual.linearVelocity = Vector2.zero;
        proyectilActual.angularVelocity = 0f;

        arrastrando = false;
        lanzado = false;

        linea.positionCount = 0;
    }

    IEnumerator CrearSiguienteProyectil()
    {
        esperandoSiguiente = true;

        yield return new WaitForSeconds(
            tiempoParaSiguiente
        );

        corrutinaSiguiente = null;

        // Si el tipo actual se ha agotado,
        // buscar automáticamente otro disponible.
        if (MunicionRestante(tipoProyectil) <= 0)
        {
            if (!SeleccionarSiguienteDisponible())
            {
                if (proyectilActual != null)
                {
                    Destroy(proyectilActual.gameObject);
                    proyectilActual = null;
                }

                esperandoSiguiente = false;
                lanzado = false;

                Debug.Log("¡Te has quedado sin munición!");
                yield break;
            }
        }

        // Crear el siguiente proyectil.
        CrearProyectil();

        lanzado = false;
        esperandoSiguiente = false;
    }

    void DibujarTrayectoria()
    {
        if (linea == null ||
            proyectilActual == null ||
            puntoLanzamiento == null)
            return;

        int puntos = puntosTrayectoria;
        float intervalo = tiempoEntrePuntos;

        Vector2 posicion = proyectilActual.position;

        Vector2 velocidadInicial =
            ((Vector2)puntoLanzamiento.position - posicion)
            * fuerza;

        linea.positionCount = puntos;

        for (int i = 0; i < puntos; i++)
        {
            float t = i * intervalo;

            Vector2 punto =
                posicion
                + velocidadInicial * t
                + 0.5f * Physics2D.gravity * t * t;

            linea.SetPosition(
                i,
                new Vector3(punto.x, punto.y, 0f)
            );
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

    // Cambiar manualmente al siguiente tipo con munición.
    public void CambiarProyectil()
    {
        if (arrastrando || lanzado || esperandoSiguiente)
            return;

        if (!SeleccionarSiguienteDisponible())
        {
            Debug.Log("¡No queda munición!");
            return;
        }

        if (proyectilActual != null)
        {
            Destroy(proyectilActual.gameObject);
            proyectilActual = null;
        }

        CrearProyectil();

        Debug.Log(
            "Proyectil seleccionado: "
            + NombreProyectil(tipoProyectil)
            + " | Munición: "
            + MunicionRestante(tipoProyectil)
        );
    }

    void GastarMunicion()
    {
        switch (tipoProyectil)
        {
            case 1:
                tornillosRestantes =
                    Mathf.Max(0, tornillosRestantes - 1);
                break;

            case 2:
                agujasRestantes =
                    Mathf.Max(0, agujasRestantes - 1);
                break;

            case 3:
                crucifijosRestantes =
                    Mathf.Max(0, crucifijosRestantes - 1);
                break;
        }

        Debug.Log(
            "Munición restante -> " +
            "Tornillos: " + tornillosRestantes +
            " | Agujas: " + agujasRestantes +
            " | Crucifijos: " + crucifijosRestantes
        );
    }

    int MunicionRestante(int tipo)
    {
        switch (tipo)
        {
            case 1:
                return tornillosRestantes;

            case 2:
                return agujasRestantes;

            case 3:
                return crucifijosRestantes;

            default:
                return 0;
        }
    }

    bool SeleccionarSiguienteDisponible()
    {
        // Comprobar los otros tipos en orden circular.
        for (int i = 1; i <= 3; i++)
        {
            int siguiente =
                ((tipoProyectil - 1 + i) % 3) + 1;

            if (MunicionRestante(siguiente) > 0)
            {
                tipoProyectil = siguiente;
                ActualizarPrefab();
                return true;
            }
        }

        return false;
    }

    void ActualizarPrefab()
    {
        switch (tipoProyectil)
        {
            case 1:
                prefabProyectil = prefabTornillo;
                break;

            case 2:
                prefabProyectil = prefabAguja;
                break;

            case 3:
                prefabProyectil = prefabCrucifijo;
                break;
        }
    }

    string NombreProyectil(int tipo)
    {
        switch (tipo)
        {
            case 1: return "Tornillo";
            case 2: return "Aguja";
            case 3: return "Crucifijo";
            default: return "Desconocido";
        }
    }

    // Métodos públicos para consultar la munición
    // desde otros scripts o desde la interfaz.
    public int ObtenerTornillosRestantes()
    {
        return tornillosRestantes;
    }

    public int ObtenerAgujasRestantes()
    {
        return agujasRestantes;
    }

    public int ObtenerCrucifijosRestantes()
    {
        return crucifijosRestantes;
    }
    public void ObtenerMunicion()
    {
        agujasRestantes += 5;
        tornillosRestantes += 5;
        crucifijosRestantes += 5;
    }
}
