using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public Button MG1, MG2, MG3, rankig, exit;

    [Header("Registro de jugador")]
    public GameObject panelNombre;
    public TMP_InputField inputNombre;
    public Button btnConfirmar, btnCambiarNombre;
    public TMP_Text textoJugador;

    [Header("Cuenta Google")]
    public Button btnLogin, btnLogout;

    private GameManager gm;

    void Start()
    {
        gm = GameManager.instance;

        MG1.onClick.AddListener(() => gm.ChangeScene("J1"));
        MG2.onClick.AddListener(() => gm.ChangeScene("J2"));
        MG3.onClick.AddListener(() => gm.ChangeScene("J3"));
        rankig.onClick.AddListener(() => gm.ChangeScene("Ranking"));
        exit.onClick.AddListener(gm.Quit);

        btnConfirmar.onClick.AddListener(ConfirmarNombre);
        btnCambiarNombre.onClick.AddListener(() => MostrarPanel(true));
        btnLogin.onClick.AddListener(Login);
        btnLogout.onClick.AddListener(Logout);

        MostrarPanel(!gm.HasPlayerName);
        RestaurarSesion();
    }

    void OnEnable()
    {
        GoogleSignInManager.OnSignInSuccess += OnGoogleToken;
        GoogleSignInManager.OnSignInError += OnGoogleError;
    }

    void OnDisable()
    {
        GoogleSignInManager.OnSignInSuccess -= OnGoogleToken;
        GoogleSignInManager.OnSignInError -= OnGoogleError;
    }

    // ---------- Nombre visible ----------
    void MostrarPanel(bool mostrar)
    {
        panelNombre.SetActive(mostrar);
        if (mostrar) inputNombre.text = gm.playerName;
        RefrescarCuenta();
    }

    void ConfirmarNombre()
    {
        string n = inputNombre.text.Trim();
        if (n.Length < 2) return;
        gm.SetPlayerName(n);
        MostrarPanel(false);
    }

    void RefrescarCuenta()
    {
        bool conectado = !string.IsNullOrEmpty(gm.uid);
        btnLogin.gameObject.SetActive(!conectado);
        btnLogout.gameObject.SetActive(conectado);
        btnLogin.interactable = true;
        textoJugador.text = gm.HasPlayerName
            ? $"Jugador: {gm.playerName}" + (conectado ? " (Google)" : " (local)")
            : "";
    }

    // ---------- Sesion ----------
    async void RestaurarSesion()
    {
        if (!await AuthService.InitAsync()) return;
        if (AuthService.LoggedIn) AplicarSesion();
    }

    void AplicarSesion()
    {
        gm.OnLoggedIn(AuthService.User.UserId, AuthService.User.DisplayName);
        if (gm.HasPlayerName) panelNombre.SetActive(false);
        RefrescarCuenta();
    }

    void Login()
    {
        btnLogin.interactable = false;                 // evita pulsaciones repetidas
        if (GoogleSignInManager.Instance == null)
        {
            Debug.LogWarning("Falta el GameObject GoogleSignInManager en la escena.");
            btnLogin.interactable = true;
            return;
        }
        GoogleSignInManager.Instance.StartSignIn();    // en el editor responde con OnSignInError
    }

    async void OnGoogleToken(string idToken)
    {
        if (await AuthService.InitAsync() && await AuthService.SignInWithGoogleAsync(idToken))
            AplicarSesion();
        else
            RefrescarCuenta();                         // se mantiene el ranking local
    }

    void OnGoogleError(string error)
    {
        Debug.LogWarning($"Google Sign-In falló: {error}");
        RefrescarCuenta();                             // vuelve a activar el boton
    }

    void Logout()
    {
        AuthService.SignOut();
        gm.OnLoggedOut();
        MostrarPanel(!gm.HasPlayerName);
    }
}