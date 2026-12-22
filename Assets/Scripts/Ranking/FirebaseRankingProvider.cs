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
        if (user == null) return;

        var doc = Db.Collection(Col(minigame)).Document(user.UserId);
        doc.GetSnapshotAsync().ContinueWithOnMainThread(t =>
        {
            if (t.IsFaulted) { Debug.LogWarning(t.Exception); return; }

            var snap = t.Result;
            if (snap.Exists)
            {
                float oldScore = (float)snap.GetValue<double>("score");
                float oldTime = (float)snap.GetValue<double>("time");
                if (!RankingService.IsBetter(entry.score, entry.time, oldScore, oldTime)) return;
            }

            doc.SetAsync(new Dictionary<string, object>
            {
                { "playerName", entry.playerName },
                { "score", (double)entry.score },
                { "time", (double)entry.time },
                { "updatedAt", FieldValue.ServerTimestamp }
            });
        });
    }

    public void GetRanking(int minigame, Action<List<RankingEntry>> onDone)
    {
        Db.Collection(Col(minigame)).OrderByDescending("score").Limit(100)
          .GetSnapshotAsync().ContinueWithOnMainThread(t =>
          {
              var list = new List<RankingEntry>();
              if (t.IsFaulted) { Debug.LogWarning(t.Exception); onDone(list); return; }

              foreach (var d in t.Result.Documents)
                  list.Add(new RankingEntry
                  {
                      uid = d.Id,
                      playerName = d.GetValue<string>("playerName"),
                      score = (float)d.GetValue<double>("score"),
                      time = (float)d.GetValue<double>("time")
                  });
              onDone(list);
          });
    }
}