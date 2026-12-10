using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{

    public TextMeshProUGUI finalScoreText;

    public void EndGame(int score)
    {
        gameObject.SetActive(true);
        finalScoreText.text = score.ToString() + " SCORE";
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
