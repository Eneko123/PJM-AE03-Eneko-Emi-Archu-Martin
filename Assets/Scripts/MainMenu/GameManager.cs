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
        bestTimerMG1 = PlayerPrefs.GetFloat("Record_TimerMG1", 0);
        bestCorrectQuestinos = PlayerPrefs.GetInt("Record_Questions", 0);
        bestTimerMG2 = PlayerPrefs.GetFloat("Record_TimerMG2", 0);
        bestEnemysFrequentlyDefeated = PlayerPrefs.GetInt("Record_EnemyDefeated", 0);
        bestTimerMG3 = PlayerPrefs.GetFloat("Record_TimerMG3", 0);
    }

    // Llamar al pulsar "Salir" (o al terminar la partida) en cada minijuego
    public void FinishMinigame(int minigame, int score, float time)
    {
        switch (minigame)
        {
            case 1:
                oleadaMax = score; timerMG1 = time;
                if (RankingService.IsBetter(score, time, bestOleadaMax, bestTimerMG1))
                {
                    oleadaMax = bestOleadaMax; timerMG1 = bestTimerMG1;
                    PlayerPrefs.SetInt("Record_Oleada", oleadaMax);
                    PlayerPrefs.SetFloat("Record_TimerMG1", timerMG1);
                }
                break;
            case 2:
                correctQuestinos = score; timerMG2 = time;
                if (RankingService.IsBetter(score, time, bestCorrectQuestinos, bestTimerMG2))
                {
                    correctQuestinos = bestCorrectQuestinos; timerMG2 = bestTimerMG2;
                    PlayerPrefs.SetInt("Record_Questions", correctQuestinos);
                    PlayerPrefs.SetFloat("Record_TimerMG2", timerMG2);
                }
                break;
            case 3:
                enemysFrequentlyDefeated = score; timerMG3 = time;
                if (RankingService.IsBetter(score, time, bestEnemysFrequentlyDefeated, bestTimerMG3))
                {
                    enemysFrequentlyDefeated = bestEnemysFrequentlyDefeated; timerMG3 = bestTimerMG3;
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
