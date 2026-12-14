using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("Estadisticas del minijuego 1 (2D)")]
    [Tooltip("Oleada maxima alcanzada")]
    public int oleadaMax = 0;
    public float timerMG1 = 0;
    public int bestOleadaMax = 0;
    public float bestTimerMG1 = 0;

    [Header("Estadisticas del minijuego 2 (GPS)")]
    [Tooltip("Preguntas bien respondidas")]
    public int correctQuestinos = 0;
    public float timerMG2 = 0;
    public int bestCorrectQuestinos = 0;
    public float bestTimerMG2 = 0;

    [Header("Estadisticas del minijuego 3 (AR)")]
    [Tooltip("Cantidad de enemigos seguidos derrotados")]
    public int enemysFrequentlyDefeated = 0;
    public float timerMG3 = 0;
    public int bestEnemysFrequentlyDefeated = 0;
    public float bestTimerMG3 = 0;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadRecords();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void OnApplicationPause(bool paused)
    {
        Time.timeScale = (paused) ? 0f : 1f;
    }


    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void LoadRecords()
    {
        bestOleadaMax = PlayerPrefs.GetInt("Record_Oleada", 0);
        bestTimerMG1 = PlayerPrefs.GetFloat("Record_TimerMG1", float.MaxValue);
        bestCorrectQuestinos = PlayerPrefs.GetInt("Record_Questions", 0);
        bestTimerMG2 = PlayerPrefs.GetFloat("Record_TimerMG2", float.MaxValue);
        bestEnemysFrequentlyDefeated = PlayerPrefs.GetInt("Record_EnemyDefeated", 0);
        bestTimerMG3 = PlayerPrefs.GetFloat("Record_TimerMG3", float.MaxValue);
    }

    // Llamar al pulsar "Salir" (o al terminar la partida) en cada minijuego
    public void FinishMinigame(int minigame)
    {
        float score, time;
        switch (minigame)
        {
            case 1:
                score = oleadaMax; time = timerMG1;
                if (RankingService.IsBetter(score, time, bestOleadaMax, bestTimerMG1))
                {
                    bestOleadaMax = oleadaMax; bestTimerMG1 = timerMG1;
                    PlayerPrefs.SetInt("Record_Oleada", oleadaMax);
                    PlayerPrefs.SetFloat("Record_TimerMG1", timerMG1);
                }
                break;
            case 2:
                score = correctQuestinos; time = timerMG2;
                if (RankingService.IsBetter(score, time, bestCorrectQuestinos, bestTimerMG2))
                {
                    bestCorrectQuestinos = correctQuestinos; bestTimerMG2 = timerMG2;
                    PlayerPrefs.SetInt("Record_Questions", correctQuestinos);
                    PlayerPrefs.SetFloat("Record_TimerMG2", timerMG2);
                }
                break;
            case 3:
                score = enemysFrequentlyDefeated; time = timerMG3;
                if (RankingService.IsBetter(score, time, bestEnemysFrequentlyDefeated, bestTimerMG3))
                {
                    bestEnemysFrequentlyDefeated = enemysFrequentlyDefeated; bestTimerMG3 = timerMG3;
                    PlayerPrefs.SetInt("Record_EnemyDefeated", enemysFrequentlyDefeated);
                    PlayerPrefs.SetFloat("Record_TimerMG3", timerMG3);
                }
                break;
            default: return;
        }
        PlayerPrefs.Save();

        // Se envía la partida actual; el servidor/provider decide si mejora el récord
        RankingService.Provider.SubmitScore(minigame,
            new RankingEntry { playerName = "Tú", score = score, time = time });
    }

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

    public struct RecordResult
    {
        public bool newBestOleada;
        public bool newBestTimer1;
        public bool newBestQuestions;
        public bool newBestTimer2;
        public bool newBestEnemysDefeated;
        public bool newBestTimer3;
    }
}
