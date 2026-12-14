using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public Button MG1, MG2, MG3, rankig, exit;

    private GameManager gm;

    private void Awake()
    {
        gm = GameManager.instance;
    }

    void Start()
    {
        MG1.onClick.AddListener(() => gm.ChangeScene("J1"));
        MG2.onClick.AddListener(() => gm.ChangeScene("J2"));
        MG3.onClick.AddListener(() => gm.ChangeScene("J3"));
        rankig.onClick.AddListener(() => gm.ChangeScene("Ranking"));
        exit.onClick.AddListener(gm.Quit);
    }
}