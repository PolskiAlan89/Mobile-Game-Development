using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{

    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public SwipeMinigame swipeMinigame;

    public void EndGame(int score)
    {
        swipeMinigame.HighScoreUpdate();
        gameObject.SetActive(true);
        finalScoreText.text = score.ToString() + " SCORE";
        highScoreText.text = "HIGHSCORE: " + PlayerPrefs.GetInt("SavedHighscore").ToString();
    }

    public void RestartButton()
    {
        SceneManager.LoadScene("SwipeMinigame");
    }

    public void MenuButton()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
