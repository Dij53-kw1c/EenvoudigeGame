using UnityEngine;

public class GameLogic : MonoBehaviour
{
    [Header("Win settings")]
    public int scoreToWin = 5;

    [Header("Time settings")]
    public float startTimeSeconds = 60f;

    [Header("References")]
    public UIManager uiManager;
    public SceneLoader sceneLoader;

    private int score = 0;
    private float timeLeft;

    void Start()
    {
        timeLeft = startTimeSeconds;

        uiManager.SetRockText(score, scoreToWin);
        uiManager.SetTimeText(timeLeft);
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;

        if (timeLeft < 0)
            timeLeft = 0;

        uiManager.SetTimeText(timeLeft);
        CheckTime();
    }

    public int CheckScore() { return score; }

    // ADD SCORE
    public void AddScore(int amount)
    {
        score += amount;
        uiManager.SetRockText(score, scoreToWin);
        CheckWin();
    }

    // CHECK WIN
    void CheckWin()
    {
        if (score >= scoreToWin)
        {
            WinGame();
        }
    }

    // CHECK TIME
    void CheckTime()
    {
        if (timeLeft <= 0)
        {
            LoseGame();
        }
    }

    // WIN GAME
    void WinGame()
    {
        sceneLoader.LoadScene("Win");
    }

    // LOSE GAME
    void LoseGame()
    {
        sceneLoader.LoadScene("GameOver");
    }
}
