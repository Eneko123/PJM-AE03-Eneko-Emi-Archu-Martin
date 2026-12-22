public static class RankingService
{
    public static IRankingProvider Provider = new RealtimeRankingProvider();

    public static bool IsBetter(float scoreA, float timeA, float scoreB, float timeB)
    {
        if (scoreA != scoreB) return scoreA > scoreB;   // más puntuación = mejor
        return timeA < timeB;                           // empate: menos tiempo = mejor
    }
}