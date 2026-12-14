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
        timeText.text = time.ToString("00:00.00");
    }
}