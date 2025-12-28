using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject levelCompletePanel;

    [Header("Texts")]
    public TMP_Text gameOverText;
    public TMP_Text levelCompleteText;

    // ==================================================
    // INIT
    // ==================================================
    void Start()
    {
        // 🔒 GARANTE que a fase sempre começa rodando
        Time.timeScale = 1f;

        // 🔒 Desativa painéis ao iniciar a cena
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);
    }

    // ==================================================
    // GAME OVER
    // ==================================================
    public void ShowGameOver()
    {
        Time.timeScale = 0f;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    // ==================================================
    // LEVEL COMPLETE
    // ==================================================
    public void ShowLevelComplete()
    {
        Debug.Log("LEVEL COMPLETE PANEL ATIVADO");

        // ⛔ NÃO pausa o tempo aqui (evita bugs entre cenas)
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
    }

    // ==================================================
    // RESTART LEVEL
    // ==================================================
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ==================================================
    // LOAD NEXT LEVEL
    // ==================================================
    public void LoadNextLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
