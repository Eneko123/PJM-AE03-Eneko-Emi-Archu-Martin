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
    private bool authBusy;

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
        btnLogin.interactable = !authBusy;
        SetGameButtonsInteractable(!authBusy);
        textoJugador.text = gm.HasPlayerName
            ? $"Jugador: {gm.playerName}" + (conectado ? " (Google)" : " (local)")
            : "";
    }

    void SetGameButtonsInteractable(bool enabled)
    {
        if (MG1 != null) MG1.interactable = enabled;
        if (MG2 != null) MG2.interactable = enabled;
        if (MG3 != null) MG3.interactable = enabled;
        if (rankig != null) rankig.interactable = enabled;
    }

    async void RestaurarSesion()
    {
        authBusy = true;
        RefrescarCuenta();
        try
        {
            if (await AuthService.InitAsync() && AuthService.LoggedIn)
                AplicarSesion();
        }
        finally
        {
            authBusy = false;
            RefrescarCuenta();
        }
    }

    void AplicarSesion()
    {
        gm.OnLoggedIn(AuthService.User.UserId, AuthService.User.DisplayName);
        if (gm.HasPlayerName) panelNombre.SetActive(false);
    }

    void Login()
    {
        if (GoogleSignInManager.Instance == null)
        {
            Debug.LogWarning("Falta el GameObject GoogleSignInManager en la escena.");
            return;
        }
        authBusy = true;
        RefrescarCuenta();
        GoogleSignInManager.Instance.StartSignIn();
    }

    async void OnGoogleToken(string idToken)
    {
        try
        {
            if (await AuthService.InitAsync() && await AuthService.SignInWithGoogleAsync(idToken))
                AplicarSesion();
            else
                Debug.LogWarning("[MainMenuUI] No se pudo autenticar en Firebase con el idToken.");
        }
        finally
        {
            authBusy = false;
            RefrescarCuenta();
        }
    }

    void OnGoogleError(string error)
    {
        Debug.LogWarning($"Google Sign-In falló: {error}");
        authBusy = false;
        RefrescarCuenta();
    }

    void Logout()
    {
        AuthService.SignOut();
        gm.OnLoggedOut();
        MostrarPanel(!gm.HasPlayerName);
    }
}