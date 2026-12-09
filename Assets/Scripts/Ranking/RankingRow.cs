using TMPro;
using UnityEngine;

public class RankingRow : MonoBehaviour
{
    public TMP_Text posText, nameText, scoreText;

    public void Set(int pos, string playerName, float score)
    {
        posText.text = pos.ToString();
        nameText.text = playerName;
        scoreText.text = score.ToString("0.##");
    }
}