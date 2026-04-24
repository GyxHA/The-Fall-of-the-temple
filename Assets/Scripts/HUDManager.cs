using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("Health")]
    public Slider healthBar;
    public Image vignette;
    public Image healthBarFill;

    [Header("Hit Marker")]
    public UnityEngine.UI.Graphic crosshair;

    [Header("Info")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI ammoText;

    [Header("Wave Announcement")]
    public TextMeshProUGUI announcementText;
    public TextMeshProUGUI intermissionText;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (ammoText != null) ammoText.gameObject.SetActive(false);
        if (announcementText != null) announcementText.gameObject.SetActive(false);
        if (intermissionText != null) intermissionText.gameObject.SetActive(false);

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

        if (healthBarFill != null)
        {
            float pct = current / max;
            healthBarFill.color = pct <= 0.3f ? Color.red : pct <= 0.6f ? Color.yellow : Color.green;
        }
    }

    public void ShowHitMarker()
    {
        if (crosshair == null) return;
        StopCoroutine("HitMarkerFlash");
        StartCoroutine(HitMarkerFlash());
    }

    IEnumerator HitMarkerFlash()
    {
        crosshair.color = Color.red;
        yield return new WaitForSeconds(0.08f);
        crosshair.color = Color.white;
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

    public void ShowWaveAnnouncement(string message)
    {
        if (announcementText == null) return;
        StopCoroutine("FadeAnnouncement");
        announcementText.text = message;
        announcementText.gameObject.SetActive(true);
        StartCoroutine(FadeAnnouncement());
    }

    IEnumerator FadeAnnouncement()
    {
        yield return new WaitForSeconds(2f);
        if (announcementText != null) announcementText.gameObject.SetActive(false);
    }

    public void ShowIntermissionTimer(int seconds)
    {
        if (intermissionText == null) return;
        intermissionText.gameObject.SetActive(true);
        intermissionText.text = "Next wave in: " + seconds + "s";
    }

    public void HideIntermissionTimer()
    {
        if (intermissionText != null) intermissionText.gameObject.SetActive(false);
    }

    public void UpdateAmmo(int current, int magazine, int reserve)
    {
        if (ammoText == null) return;
        ammoText.gameObject.SetActive(true);
        ammoText.text = current + " / " + reserve;
    }
}
