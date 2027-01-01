using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.Rendering;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class SwipeMinigame : MonoBehaviour
{

    const float minSwipeDp = 50f;
    const float maxSwipeTime = 1f;
    float timer;
    float intermissionTimer;
    float positionCooldown = 0.5f;
    float difficulty = 0.9f;
    float failTime;
    int randomPosition;
    int score;
    bool canGetScore = true;
    public bool gameOver = false;
    public TextMeshProUGUI swipeDirection;
    public TextMeshProUGUI scoreText;
    public GameOver gameOverScript;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        TouchSimulation.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        TouchSimulation.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowDirection();
    }

    // Update is called once per frame
    void Update()
    {

        if (canGetScore && !gameOver)
        {
            timer += Time.deltaTime;
        }
        else if (!canGetScore && !gameOver)
        {
            intermissionTimer += Time.deltaTime;
        }

        if (intermissionTimer >= positionCooldown && !canGetScore)
        {
            timer = 0;
            intermissionTimer = 0;
            ShowDirection();
        }

        if (timer >= failTime && canGetScore)
        {
            GameOver();
        }

        if (!gameOver)
        {
            scoreText.text = "Score: " + score;
        }
        else
        {
            scoreText.text = "";
            swipeDirection.text = "";
        }

        if (swipeDirection.text == "Great Job!")
        {
            swipeDirection.color = Color.green;
        }
        else
        {
            swipeDirection.color = Color.white;
        }

        foreach (var touch in Touch.activeTouches)
        {
                if (touch.phase == TouchPhase.Moved && !Pause.isGamePaused) // Check if finger has moved
                {
                    CheckSwipe(touch);
                }
        }
    }

    void ShowDirection() // Determining which direction should be next
    {
        randomPosition = Random.Range(0, 4);
        canGetScore = true;
        difficulty = difficulty + 0.1f;
        failTime = 4f / Mathf.Sqrt(difficulty);
        if (randomPosition == 0)
        {
            swipeDirection.text = "Swipe Right";
        }
        else if (randomPosition == 1)
        {
            swipeDirection.text = "Swipe Up";
        }
        else if (randomPosition == 2)
        {
            swipeDirection.text = "Swipe Left";
        }
        else if (randomPosition == 3)
        {
            swipeDirection.text = "Swipe Down";
        }
    }

    void SuccessfulSwipe()
    {
        canGetScore = false;
        timer = 0;
        intermissionTimer = 0;
        swipeDirection.text = "Great Job!";
        Handheld.Vibrate();
        score++;
    }

    void GameOver()
    {
        gameOverScript.EndGame(score);
        Handheld.Vibrate();
        gameOver = true;
    }

    public void HighScoreUpdate()
    {
        if (PlayerPrefs.HasKey("SavedHighscore"))
        {
            if (score > PlayerPrefs.GetInt("SavedHighscore"))
            {
                PlayerPrefs.SetInt("SavedHighscore", score);
            }
        }
        else
        {
            PlayerPrefs.SetInt("SavedHighscore", score);
        }
    }

    void OnSwipe(Vector2 vector2) // Giving score if player swipes in the right direction
    {
        switch (vector2.x, vector2.y)
        {
            case (1, 0):
                if (randomPosition == 0 && canGetScore)
                {
                    SuccessfulSwipe();
                }
                else if (randomPosition != 0 && canGetScore)
                {
                    GameOver();
                }
                Debug.Log("Swiped right");
                break;
            case (0, 1):
                if (randomPosition == 1 && canGetScore)
                {
                    SuccessfulSwipe();
                }
                else if (randomPosition != 1 && canGetScore)
                {
                    GameOver();
                }
                Debug.Log("Swiped up");
                break;
            case (-1, 0):
                if (randomPosition == 2 && canGetScore)
                {
                    SuccessfulSwipe();
                }
                else if (randomPosition != 2 && canGetScore)
                {
                    GameOver();
                }
                Debug.Log("Swiped left");
                break;
            case (0, -1):
                if (randomPosition == 3 && canGetScore)
                {
                    SuccessfulSwipe();
                }
                else if (randomPosition != 3 && canGetScore)
                {
                    GameOver();
                }
                Debug.Log("Swiped down");
                break;
        }
    }

    void CheckSwipe(Touch touch) // Checks if finger has swiped to a direction
    {
        Vector2 delta = touch.screenPosition - touch.startScreenPosition;
        float dpi = Screen.dpi > 0 ? Screen.dpi : 160f;
        float distanceDp = delta.magnitude / (dpi / 160f);
        float time = (float) (touch.time - touch.startTime);

        if (distanceDp < minSwipeDp || time > maxSwipeTime) // If the player swipes too little or takes too long to swipe the code doesn't run
        {
            return;
        }

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y)) // Checking which direction has been swiped
        {
            OnSwipe(delta.x > 0 ? Vector2.right : Vector2.left);
        }
        else
        {
            OnSwipe(delta.y > 0 ? Vector2.up : Vector2.down);
        }
    }
}
