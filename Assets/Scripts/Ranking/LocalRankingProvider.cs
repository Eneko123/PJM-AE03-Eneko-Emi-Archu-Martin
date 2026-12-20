using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalRankingProvider : IRankingProvider
{
    [Serializable]
    public class RankingData { public List<RankingEntry> entries = new List<RankingEntry>(); }

    static string Key(int minigame) => $"Ranking_MG{minigame}";

    static List<RankingEntry> Load(int minigame)
    {
        string json = PlayerPrefs.GetString(Key(minigame), "");
        if (string.IsNullOrEmpty(json)) return new List<RankingEntry>();
        var data = JsonUtility.FromJson<RankingData>(json);
        return data?.entries ?? new List<RankingEntry>();
    }

    static void Save(int minigame, List<RankingEntry> list)
    {
        PlayerPrefs.SetString(Key(minigame), JsonUtility.ToJson(new RankingData { entries = list }));
        PlayerPrefs.Save();
    }

    public void SubmitScore(int minigame, RankingEntry entry)
    {
        var list = Load(minigame);
        int i = list.FindIndex(e =>
            string.Equals(e.playerName, entry.playerName, StringComparison.OrdinalIgnoreCase));

        if (i < 0) list.Add(entry);                                   // jugador nuevo
        else if (RankingService.IsBetter(entry.score, entry.time,
                                         list[i].score, list[i].time))
            list[i] = entry;                                          // mejora su marca

        Save(minigame, list);
    }

    public void GetRanking(int minigame, Action<List<RankingEntry>> onDone) => onDone(Load(minigame));
}