using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingUI : MonoBehaviour
{
    [Header("UI")]
    public Button btnMG1, btnMG2, btnMG3, btnBack;
    public TMP_Text titleText;
    public Transform rowsContainer;   
    public RankingRow rowPrefab;      // prefab con 4 TMP_Text: posición, nombre, puntuación y tiempo

    IRankingProvider provider;

    void Start()
    {
        provider = RankingService.Provider;

        btnMG1.onClick.AddListener(() => Show(1));
        btnMG2.onClick.AddListener(() => Show(2));
        btnMG3.onClick.AddListener(() => Show(3));
        btnBack.onClick.AddListener(() => GameManager.instance.ChangeScene("MainMenu"));

        Show(1);
    }

    void Show(int minigame)
    {
        titleText.text = $"Ranking - Minijuego {minigame}";
        provider.GetRanking(minigame, Populate);
    }

    void Populate(List<RankingEntry> entries)
    {
        foreach (Transform child in rowsContainer) Destroy(child.gameObject);

        entries.Sort((a, b) =>
            RankingService.IsBetter(a.score, a.time, b.score, b.time) ? -1 :
            RankingService.IsBetter(b.score, b.time, a.score, a.time) ? 1 : 0);

        string yo = GameManager.instance.playerName;
        for (int i = 0; i < entries.Count; i++)
        {
            var e = entries[i];
            string nombre = string.Equals(e.playerName, yo, System.StringComparison.OrdinalIgnoreCase)
                ? e.playerName + " (tú)" : e.playerName;
            Instantiate(rowPrefab, rowsContainer).Set(i + 1, nombre, e.score, e.time);
        }
    }
}