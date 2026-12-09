using System;
using System.Collections.Generic;

public class LocalRankingProvider : IRankingProvider
{
    public void GetRanking(int minigame, Action<List<RankingEntry>> onDone)
    {
        var gm = GameManager.instance;
        var list = new List<RankingEntry>();

        switch (minigame)
        {
            case 1: list.Add(new RankingEntry { playerName = "Tú", score = gm.bestOleadaMax }); break;
            case 2: list.Add(new RankingEntry { playerName = "Tú", score = gm.bestCorrectQuestinos }); break;
            case 3: list.Add(new RankingEntry { playerName = "Tú", score = gm.bestEnemysFrequentlyDefeated }); break;
        }
        onDone(list);
    }
}