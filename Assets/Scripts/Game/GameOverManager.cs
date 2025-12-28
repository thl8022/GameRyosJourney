using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameOverManager : MonoBehaviour
{
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public Button restartButton;
    public TextMeshProUGUI gameOverText;

    [Header("Level Complete UI")]
    public GameObject levelCompletePanel;     // novo painel
    public TextMeshProUGUI levelCompleteText; // texto do painel
    public Button continueButton;             // botão continuar
    public string nextSceneName;               // próxima fase

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
    }

    // ---------------- GAME OVER ----------------
    public void ShowGameOver()
    {
        Time.timeScale = 0f;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ---------------- LEVEL COMPLETE ----------------
    public void ShowLevelComplete()
    {
        Time.timeScale = 0f;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            if (levelCompleteText != null)
                levelCompleteText.text = "Fase Concluída!";
        }
    }

    public void ContinueToNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}
