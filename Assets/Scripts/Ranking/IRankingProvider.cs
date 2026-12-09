using System;
using System.Collections.Generic;

public struct RankingEntry
{
    public string playerName;
    public float score;
}

public interface IRankingProvider
{
    // minigame: 1, 2 o 3
    void GetRanking(int minigame, Action<List<RankingEntry>> onDone);
}