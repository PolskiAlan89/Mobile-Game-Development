using TMPro;
using UnityEngine;

public class GameOver : MonoBehaviour
{

    public TextMeshProUGUI finalScoreText;

    public void EndGame(int score)
    {
        gameObject.SetActive(true);
        finalScoreText.text = score.ToString() + " SCORE";
    }


}
