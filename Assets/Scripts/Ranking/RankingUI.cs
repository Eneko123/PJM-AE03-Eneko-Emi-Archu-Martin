using System;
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
    public RankingRow rowPrefab;

    private int _requestVersion;

    void Start()
    {
        btnMG1.onClick.AddListener(() => Show(1));
        btnMG2.onClick.AddListener(() => Show(2));
        btnMG3.onClick.AddListener(() => Show(3));
        btnBack.onClick.AddListener(() => GameManager.instance.ChangeScene("MainMenu"));

        Show(1);
    }

    void Show(int minigame)
    {
        int requestId = ++_requestVersion;
        titleText.text = $"Ranking - Minijuego {minigame}";

        RankingService.Provider.GetRanking(minigame, entries =>
        {
            if (this == null || !isActiveAndEnabled) return;
            if (requestId != _requestVersion) return;
            Populate(entries);
        });
    }

    void Populate(List<RankingEntry> entries)
    {
        if (entries == null) entries = new List<RankingEntry>();

        foreach (Transform child in rowsContainer) Destroy(child.gameObject);

        entries.Sort((a, b) =>
            RankingService.IsBetter(a.score, a.time, b.score, b.time) ? -1 :
            RankingService.IsBetter(b.score, b.time, a.score, a.time) ? 1 : 0);

        var gm = GameManager.instance;
        string myUid = gm != null ? gm.uid : null;
        string yo = gm != null ? gm.playerName : "";

        for (int i = 0; i < entries.Count; i++)
        {
            var e = entries[i];
            bool esMio = !string.IsNullOrEmpty(myUid)
                ? e.uid == myUid
                : string.Equals(e.playerName, yo, StringComparison.OrdinalIgnoreCase);

            string nombre = esMio ? $"{e.playerName} (tú)" : e.playerName;
            Instantiate(rowPrefab, rowsContainer).Set(i + 1, nombre, e.score, e.time);
        }
    }
}