using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingUI : MonoBehaviour
{
    [Header("UI")]
    public Button btnMG1, btnMG2, btnMG3, btnBack;
    public TMP_Text titleText;
    public Transform rowsContainer;   // con Vertical Layout Group
    public RankingRow rowPrefab;      // prefab con 3 TMP_Text: posición, nombre, puntuación

    IRankingProvider provider;

    void Start()
    {
        provider = new LocalRankingProvider(); // luego: new FirebaseRankingProvider()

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
        for (int i = 0; i < entries.Count; i++)
        {
            var row = Instantiate(rowPrefab, rowsContainer);
            row.Set(i + 1, entries[i].playerName, entries[i].score, entries[i].time);
        }
    }
}