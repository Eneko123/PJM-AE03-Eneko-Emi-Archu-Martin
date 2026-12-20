using TMPro;
using UnityEngine;

public class RankingRow : MonoBehaviour
{
    public TMP_Text posText, nameText, scoreText, timeText;

    public void Set(int pos, string playerName, float score, float time)
    {
        posText.text = pos.ToString();
        nameText.text = playerName;
        scoreText.text = score.ToString("0.##");
        int m = (int)(time / 60);
        timeText.text = $"{m:00}:{time % 60:00.00}";
    }
}