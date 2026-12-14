public static class RankingService
{
    // Cambiar aquí por FirebaseRankingProvider cuando exista
    public static IRankingProvider Provider = new LocalRankingProvider();

    // true si (scoreA, timeA) es mejor que (scoreB, timeB)
    public static bool IsBetter(float scoreA, float timeA, float scoreB, float timeB)
    {
        if (scoreA != scoreB) return scoreA > scoreB;   // más puntuación = mejor
        return timeA < timeB;                           // empate: menos tiempo = mejor
    }
}