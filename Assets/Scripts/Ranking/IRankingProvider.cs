using System;
using System.Collections.Generic;

[System.Serializable]

public struct RankingEntry
{
    public string uid;
    public string playerName;
    public float score;
    public float time;
}

public interface IRankingProvider
{
    void SubmitScore(int minigame, RankingEntry entry);
    void GetRanking(int minigame, System.Action<List<RankingEntry>> onDone);
}