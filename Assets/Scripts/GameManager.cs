using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int Wave { get; private set; } = 1;

    public event System.Action<int> onScoreChanged;
    public event System.Action<int> onWaveChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int points)
    {
        Score += points;
        onScoreChanged?.Invoke(Score);
    }

    public void SetWave(int wave)
    {
        Wave = wave;
        onWaveChanged?.Invoke(Wave);
    }

    public void TriggerGameOver()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }

    public void ResetGame()
    {
        Score = 0;
        Wave = 1;
        onScoreChanged?.Invoke(Score);
        onWaveChanged?.Invoke(Wave);
    }
}
