using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score { get; private set; }
    public int Wave { get; private set; } = 1;
    public int Coins { get; private set; }
    public bool IsGameOver { get; private set; }

    public event System.Action<int> onScoreChanged;
    public event System.Action<int> onWaveChanged;
    public event System.Action<int> onCoinsChanged;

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

    public void AddCoins(int amount)
    {
        Coins += amount;
        onCoinsChanged?.Invoke(Coins);
    }

    public bool SpendCoins(int amount)
    {
        if (Coins < amount) return false;
        Coins -= amount;
        onCoinsChanged?.Invoke(Coins);
        return true;
    }

    public void SetWave(int wave)
    {
        Wave = wave;
        onWaveChanged?.Invoke(Wave);
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }

    public void ResetGame()
    {
        IsGameOver = false;
        Score = 0;
        Wave = 1;
        Coins = 0;
        onScoreChanged?.Invoke(Score);
        onWaveChanged?.Invoke(Wave);
        onCoinsChanged?.Invoke(Coins);
    }
}
