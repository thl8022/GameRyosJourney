using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Portal")]
    public GameObject portal;

    [Header("Mensagem do Portal")]
    public string portalMessage = "Portal Liberado!";

    [Header("Som")]
    public AudioClip portalUnlockedSFX;

    // ======================================================
    // FLUXO DE FASE
    // ======================================================
    [Header("Fluxo da Fase")]
    public bool isFinalLevel = false;
    public string nextSceneName;

    [Header("Mensagem Final")]
    [TextArea(4, 6)]
    public string finalMessage =
        "Obrigado por jogar!\n\n" +
        "Este projeto foi desenvolvido como aprendizado\n" +
        "e paixão por games.\n\n" +
        "Talvez esta jornada termine aqui...\n" +
        "ou talvez seja apenas o começo.";

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        if (portal != null)
            portal.SetActive(false);
    }

    // ======================================================
    // CHAMADO PELO INIMIGO FINAL
    // ======================================================
    public void FinalEnemyDefeated()
    {
        LiberarPortal();
    }

    // ======================================================
    // LIBERA PORTAL + FEEDBACK
    // ======================================================
    public void LiberarPortal()
    {
        // 🌀 ATIVA PORTAL
        if (portal != null)
            portal.SetActive(true);

        // 🖥️ MENSAGEM (MESMO PADRÃO DOS POWERUPS)
        PowerupUI powerupUI = FindFirstObjectByType<PowerupUI>();

        if (powerupUI != null)
        {
            powerupUI.ShowMessage(portalMessage);
        }
        else
        {
            Debug.LogWarning("⚠ PowerupUI não encontrado na cena");
        }

        // 🔊 SOM
        if (portalUnlockedSFX != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(portalUnlockedSFX);
        }

        Debug.Log("✅ Portal liberado");
    }

    // ======================================================
    // BOTÃO "CONTINUAR" DA TELA FASE CONCLUÍDA
    // ======================================================
    public void OnContinuePressed()
    {
        Time.timeScale = 1f;

        if (isFinalLevel)
        {
            MostrarMensagemFinal();
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    // ======================================================
    // FIM DO JOGO
    // ======================================================
    private void MostrarMensagemFinal()
    {
        PowerupUI powerupUI = FindFirstObjectByType<PowerupUI>();

        if (powerupUI != null)
        {
            powerupUI.ShowMessage(finalMessage);
        }

        Debug.Log("🏁 Jogo finalizado – mensagem exibida");
    }
}
