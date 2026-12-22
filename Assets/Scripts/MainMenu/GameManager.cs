using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public string playerName { get; private set; }
    public bool HasPlayerName => !string.IsNullOrWhiteSpace(playerName);
    const string NameKey = "PlayerName";
    public string uid { get; private set; }

    [Header("Estadisticas del minijuego 1 (2D)")]
    public int oleadaMax = 0;
    public float timerMG1 = 0;
    public int bestOleadaMax = 0;
    public float bestTimerMG1 = 0;

    [Header("Estadisticas del minijuego 2 (GPS)")]
    public int correctQuestinos = 0;
    public float timerMG2 = 0;
    public int bestCorrectQuestinos = 0;
    public float bestTimerMG2 = 0;

    [Header("Estadisticas del minijuego 3 (AR)")]
    public int enemysFrequentlyDefeated = 0;
    public float timerMG3 = 0;
    public int bestEnemysFrequentlyDefeated = 0;
    public float bestTimerMG3 = 0;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        playerName = PlayerPrefs.GetString(NameKey, "");
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void OnApplicationPause(bool paused)
    {
        Time.timeScale = paused ? 0f : 1f;
    }

    public void SetPlayerName(string n)
    {
        playerName = (n ?? "").Trim();
        PlayerPrefs.SetString(NameKey, playerName);
        PlayerPrefs.Save();
        LoadRecords();
    }

    public void LoadRecords()
    {
        var p = RankingService.Provider;
        p.GetRanking(1, l => { var e = Mine(l); bestOleadaMax = (int)e.score; bestTimerMG1 = e.time; });
        p.GetRanking(2, l => { var e = Mine(l); bestCorrectQuestinos = (int)e.score; bestTimerMG2 = e.time; });
        p.GetRanking(3, l => { var e = Mine(l); bestEnemysFrequentlyDefeated = (int)e.score; bestTimerMG3 = e.time; });
    }

    public void FinishMinigame(int minigame, int score, float time)
    {
        if (!HasPlayerName)
        {
            Debug.LogWarning("[GameManager] FinishMinigame omitido: falta playerName.");
            return;
        }

        switch (minigame)
        {
            case 1:
                oleadaMax = score; timerMG1 = time;
                if (RankingService.IsBetter(score, time, bestOleadaMax, bestTimerMG1))
                { bestOleadaMax = score; bestTimerMG1 = time; }
                break;
            case 2:
                correctQuestinos = score; timerMG2 = time;
                if (RankingService.IsBetter(score, time, bestCorrectQuestinos, bestTimerMG2))
                { bestCorrectQuestinos = score; bestTimerMG2 = time; }
                break;
            case 3:
                enemysFrequentlyDefeated = score; timerMG3 = time;
                if (RankingService.IsBetter(score, time, bestEnemysFrequentlyDefeated, bestTimerMG3))
                { bestEnemysFrequentlyDefeated = score; bestTimerMG3 = time; }
                break;
            default:
                return;
        }

        try
        {
            string displayName = Firebase.Auth.FirebaseAuth.DefaultInstance?.CurrentUser?.DisplayName;
            if (string.IsNullOrEmpty(displayName))
                displayName = PlayerPrefs.GetString("PlayerName", "Jugador");

            var entry = new RankingEntry
            {
                playerName = displayName,
                score = score,
                time = time
            };

            RankingService.Provider?.SubmitScore(minigame, entry);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[GameManager] No se pudo enviar ranking al salir: {ex.Message}");
        }
    }

    public void OnLoggedIn(string newUid, string displayName)
    {
        uid = newUid;
        if (!HasPlayerName && !string.IsNullOrWhiteSpace(displayName))
        {
            playerName = displayName.Trim();
            PlayerPrefs.SetString(NameKey, playerName);
            PlayerPrefs.Save();
        }

        RankingService.Provider = new RealtimeRankingProvider();
        Debug.Log($"[GameManager] Sesión Firebase activa: {uid} ({playerName})");
        LoadRecords();
    }

    public void OnLoggedOut()
    {
        uid = null;
        RankingService.Provider = new LocalRankingProvider();
        Debug.Log("[GameManager] Sesión cerrada, usando ranking local.");
        LoadRecords();
    }

    RankingEntry Mine(List<RankingEntry> list) =>
        list.Find(e => !string.IsNullOrEmpty(uid)
            ? e.uid == uid
            : string.Equals(e.playerName, playerName, StringComparison.OrdinalIgnoreCase));

    public void ChangeScene(string esceneName)
    {
        SceneManager.LoadScene(esceneName);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}