using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI waveText;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            if (scoreText != null) scoreText.text = "Final Score: " + GameManager.Instance.Score.ToString("N0");
            if (waveText != null) waveText.text = "Waves Survived: " + (GameManager.Instance.Wave - 1);
        }
    }

    public void Restart()
    {
        GameManager.Instance?.ResetGame();
        SceneManager.LoadScene("SampleScene");
    }

    public void GoToMainMenu()
    {
        GameManager.Instance?.ResetGame();
        SceneManager.LoadScene("MainMenu");
    }
}
