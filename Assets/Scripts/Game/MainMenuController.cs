using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        // 🔥 RESET TOTAL DAS VIDAS (novo jogo)
        PlayerPrefs.DeleteKey("Lives");

        Time.timeScale = 1f;
        

        SceneManager.LoadScene("Fase1_Floresta");
    }
}
