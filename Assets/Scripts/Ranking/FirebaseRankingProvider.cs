using System;
using System.Collections.Generic;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Firestore;
using UnityEngine;

public class FirebaseRankingProvider : IRankingProvider
{
    static FirebaseFirestore Db => FirebaseFirestore.DefaultInstance;
    static string Col(int mg) => $"ranking_mg{mg}";

    public void SubmitScore(int minigame, RankingEntry entry)
    {
        var user = FirebaseAuth.DefaultInstance.CurrentUser;
        if (user == null)
        {
            Debug.LogWarning($"[FirebaseRanking] SubmitScore cancelado en MG{minigame}: usuario no autenticado.");
            return;
        }

        string safeName = !string.IsNullOrWhiteSpace(entry.playerName)
            ? entry.playerName.Trim()
            : (!string.IsNullOrWhiteSpace(user.DisplayName) ? user.DisplayName.Trim() : "Jugador");

        var doc = Db.Collection(Col(minigame)).Document(user.UserId);
        doc.GetSnapshotAsync().ContinueWithOnMainThread(t =>
        {
            if (t.IsFaulted)
            {
                Debug.LogWarning($"[FirebaseRanking] Error leyendo MG{minigame}: {t.Exception}");
                return;
            }

            var snap = t.Result;
            if (snap.Exists)
            {
                float oldScore = ReadFloat(snap, "score");
                float oldTime = ReadFloat(snap, "time");
                if (!RankingService.IsBetter(entry.score, entry.time, oldScore, oldTime))
                {
                    Debug.Log($"[FirebaseRanking] MG{minigame}: marca no supera el récord actual ({oldScore} / {oldTime}).");
                    return;
                }
            }

            var payload = new Dictionary<string, object>
            {
                { "uid", user.UserId },
                { "playerName", safeName },
                { "score", (double)entry.score },
                { "time", (double)entry.time },
                { "updatedAt", FieldValue.ServerTimestamp }
            };

            doc.SetAsync(payload, SetOptions.MergeAll).ContinueWithOnMainThread(writeTask =>
            {
                if (writeTask.IsFaulted)
                    Debug.LogWarning($"[FirebaseRanking] Error guardando MG{minigame}: {writeTask.Exception}");
                else
                    Debug.Log($"[FirebaseRanking] MG{minigame} guardado para {user.UserId} ({safeName}: {entry.score}).");
            });
        });
    }

    public void GetRanking(int minigame, Action<List<RankingEntry>> onDone)
    {
        Db.Collection(Col(minigame)).OrderByDescending("score").Limit(100)
          .GetSnapshotAsync().ContinueWithOnMainThread(t =>
          {
              var list = new List<RankingEntry>();
              if (t.IsFaulted)
              {
                  Debug.LogWarning($"[FirebaseRanking] Error cargando MG{minigame}: {t.Exception}");
                  onDone?.Invoke(list);
                  return;
              }

              foreach (var d in t.Result.Documents)
              {
                  string uid = d.ContainsField("uid") && d.TryGetValue("uid", out string u) && !string.IsNullOrEmpty(u)
                      ? u
                      : d.Id;
                  string name = d.TryGetValue("playerName", out string n) && !string.IsNullOrWhiteSpace(n)
                      ? n
                      : "Jugador";

                  list.Add(new RankingEntry
                  {
                      uid = uid,
                      playerName = name,
                      score = ReadFloat(d, "score"),
                      time = ReadFloat(d, "time")
                  });
              }

              onDone?.Invoke(list);
          });
    }

    static float ReadFloat(DocumentSnapshot snap, string field)
    {
        if (!snap.Exists || !snap.ContainsField(field)) return 0f;
        object raw = snap.GetValue<object>(field);
        if (raw == null) return 0f;
        if (raw is double d) return (float)d;
        if (raw is float f) return f;
        if (raw is long l) return l;
        if (raw is int i) return i;
        return float.TryParse(raw.ToString(), out float parsed) ? parsed : 0f;
    }
}