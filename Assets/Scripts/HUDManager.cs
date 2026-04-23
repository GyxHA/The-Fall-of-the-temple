using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("Health")]
    public Slider healthBar;
    public Image vignette;

    [Header("Info")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI scoreText;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        PlayerHealth ph = FindObjectOfType<PlayerHealth>();
        if (ph != null)
            ph.onHealthChanged.AddListener(UpdateHealth);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.onScoreChanged += UpdateScore;
            GameManager.Instance.onWaveChanged += UpdateWave;
            UpdateScore(GameManager.Instance.Score);
            UpdateWave(GameManager.Instance.Wave);
        }
    }

    public void UpdateHealth(float current, float max)
    {
        if (healthBar != null)
            healthBar.value = current / max;

        if (vignette != null)
        {
            float t = 1f - (current / max);
            float alpha = Mathf.Clamp01((t - 0.5f) * 2f) * 0.65f;
            Color c = vignette.color;
            c.a = alpha;
            vignette.color = c;
        }
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString("N0");
    }

    public void UpdateWave(int wave)
    {
        if (waveText != null)
            waveText.text = "Wave " + wave;
    }
}
