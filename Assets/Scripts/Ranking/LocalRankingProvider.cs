using System.Collections.Generic;

public class LocalRankingProvider : IRankingProvider
{
    public void SubmitScore(int minigame, RankingEntry entry) { } // ya se guarda en PlayerPrefs

    public void GetRanking(int minigame, System.Action<List<RankingEntry>> onDone)
    {
        var gm = GameManager.instance;
        var list = new List<RankingEntry>();
        switch (minigame)
        {
            case 1: list.Add(new RankingEntry { playerName = "Tú", score = gm.bestOleadaMax, time = gm.bestTimerMG1 }); break;
            case 2: list.Add(new RankingEntry { playerName = "Tú", score = gm.bestCorrectQuestinos, time = gm.bestTimerMG2 }); break;
            case 3: list.Add(new RankingEntry { playerName = "Tú", score = gm.bestEnemysFrequentlyDefeated, time = gm.bestTimerMG3 }); break;
        }
        onDone(list);
    }
}