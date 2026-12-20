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

    private GameManager gm;

    void Start()
    {
        gm = GameManager.instance;   // en Start, para que GameManager ya exista

        MG1.onClick.AddListener(() => gm.ChangeScene("J1"));
        MG2.onClick.AddListener(() => gm.ChangeScene("J2"));
        MG3.onClick.AddListener(() => gm.ChangeScene("J3"));
        rankig.onClick.AddListener(() => gm.ChangeScene("Ranking"));
        exit.onClick.AddListener(gm.Quit);

        btnConfirmar.onClick.AddListener(ConfirmarNombre);
        btnCambiarNombre.onClick.AddListener(() => MostrarPanel(true));

        MostrarPanel(!gm.HasPlayerName);   // primera vez: pide el nombre
    }

    void MostrarPanel(bool mostrar)
    {
        panelNombre.SetActive(mostrar);
        if (mostrar) inputNombre.text = gm.playerName;
        textoJugador.text = gm.HasPlayerName ? $"Jugador: {gm.playerName}" : "";
    }

    void ConfirmarNombre()
    {
        string n = inputNombre.text.Trim();
        if (n.Length < 2) return;          // validación minima
        gm.SetPlayerName(n);
        MostrarPanel(false);
    }
}