using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public static bool isGamePaused = false;
    public GameObject pauseMenu;
    public GameObject gameOverMenu;

    private void OnApplicationPause(bool pause)
    {
        if (!gameOverMenu.activeInHierarchy)
        {
            isGamePaused = true;
        }
    }

    public void Resume()
    {
        isGamePaused = false;
    }

    public void MenuButton()
    {
        isGamePaused = false;
        SceneManager.LoadScene("MainMenu");
    }

    private void Update()
    {
        if (isGamePaused)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
        }
        else if (!isGamePaused)
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
