using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Firebase;
using Firebase.Database;
using UnityEngine;

public class RealtimeRankingProvider : IRankingProvider
{
    private const string DatabaseUrl = "https://emea-66fb3-default-rtdb.europe-west1.firebasedatabase.app";

    private static readonly ConcurrentQueue<Action> MainThreadQueue = new ConcurrentQueue<Action>();
    private static SynchronizationContext _unityContext;
    private static bool _dispatcherInstalled;

    private DatabaseReference Root
    {
        get
        {
            var app = FirebaseApp.DefaultInstance;
            var db = FirebaseDatabase.GetInstance(app, DatabaseUrl);
            return db.RootReference;
        }
    }

    public RealtimeRankingProvider()
    {
        EnsureMainThreadDispatcher();
    }

    public void GetRanking(int minigame, Action<List<RankingEntry>> onDone)
    {
        EnsureMainThreadDispatcher();
        string mgKey = $"MG{minigame}";

        Root.Child("rankings").Child(mgKey).GetValueAsync().ContinueWith(task =>
        {
            var result = new List<RankingEntry>();

            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogWarning($"[RealtimeRanking] Error leyendo {mgKey}: {task.Exception}");
                EnqueueMainThread(() => onDone?.Invoke(result));
                return;
            }

            DataSnapshot snapshot = task.Result;
            if (snapshot != null && snapshot.Exists)
            {
                foreach (var child in snapshot.Children)
                {
                    string uid = child.Key;
                    string playerName = child.Child("playerName").Value?.ToString() ?? "Jugador";
                    int score = child.Child("score").Value != null ? Convert.ToInt32(child.Child("score").Value) : 0;
                    float time = child.Child("time").Value != null ? Convert.ToSingle(child.Child("time").Value) : 0f;

                    result.Add(new RankingEntry
                    {
                        uid = uid,
                        playerName = playerName,
                        score = score,
                        time = time
                    });
                }
            }

            EnqueueMainThread(() => onDone?.Invoke(result));
        });
    }

    public void SubmitScore(int minigame, RankingEntry entry)
    {
        if (string.IsNullOrEmpty(entry.playerName) && entry.score == 0 && entry.time == 0f) return;

        var auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
        string uid = auth?.CurrentUser?.UserId;
        if (string.IsNullOrEmpty(uid))
        {
            Debug.LogWarning("[RealtimeRanking] Sin sesión de Firebase; no se envía puntuación.");
            return;
        }

        string mgKey = $"MG{minigame}";
        var data = new Dictionary<string, object>
        {
            { "playerName", string.IsNullOrEmpty(entry.playerName) ? (auth.CurrentUser.DisplayName ?? "Jugador") : entry.playerName },
            { "score", entry.score },
            { "time", entry.time }
        };

        Root.Child("rankings").Child(mgKey).Child(uid).SetValueAsync(data).ContinueWith(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
                Debug.LogWarning($"[RealtimeRanking] Error enviando {mgKey}: {task.Exception}");
        });
    }

    private static void EnsureMainThreadDispatcher()
    {
        if (_unityContext == null && SynchronizationContext.Current != null)
            _unityContext = SynchronizationContext.Current;

        if (_dispatcherInstalled) return;
        _dispatcherInstalled = true;

        var go = new GameObject("[RankingMainThreadDispatcher]");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.hideFlags = HideFlags.HideInHierarchy;
        go.AddComponent<DispatcherBehaviour>();
    }

    private static void EnqueueMainThread(Action action)
    {
        if (action == null) return;

        if (_unityContext != null)
        {
            _unityContext.Post(_ => action(), null);
            return;
        }

        MainThreadQueue.Enqueue(action);
    }

    private sealed class DispatcherBehaviour : MonoBehaviour
    {
        private void Update()
        {
            while (MainThreadQueue.TryDequeue(out var action))
            {
                try
                {
                    action?.Invoke();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
        }
    }
}