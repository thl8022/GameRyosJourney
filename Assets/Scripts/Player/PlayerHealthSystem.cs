using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerHealthSystem : MonoBehaviour
{
    public int CurrentLives => currentLives;

    [Header("Life")]
    public int startLives = 3;
    private int currentLives;

    [Header("Fall Settings")]
    public float fallDeathY = -5f;

    [Header("Invincibility")]
    public float invincibleTime = 2f;
    public float blinkSpeed = 0.15f;

    private bool isInvincible = false;
    private bool isDying = false; // 🔧 FIX: estado dominante de morte

    [Header("Respawn")]
    public Transform respawnPoint;
    public float respawnDelay = 1.5f;

    [Header("UI")]
    public TextMeshProUGUI lifeText;
    public GameObject gameOverPanel;

    // Components
    private Animator anim;
    private SpriteRenderer sr;
    private PlayerController controller;

    // --------------------------------------------------
    void Awake()
    {
        if (PlayerPrefs.HasKey("Lives"))
        {
            currentLives = PlayerPrefs.GetInt("Lives");
            PlayerPrefs.DeleteKey("Lives"); // 🔥 usa uma vez só
        }
        else
        {
            currentLives = startLives;
        }

        if (respawnPoint == null)
        {
            GameObject rp = new GameObject("RespawnPoint");
            respawnPoint = rp.transform;
            respawnPoint.position = transform.position;
        }
    }

    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        controller = GetComponent<PlayerController>();

        UpdateLivesUI();
        gameOverPanel.SetActive(false);
        anim.ResetTrigger("Hit");
    }

    void Update()
    {
        CheckFallDeath();
    }

    // --------------------------------------------------
    void CheckFallDeath()
    {
        if (transform.position.y < fallDeathY)
        {
            TakeDamage(true); // 🔧 FIX: buraco ignora invencibilidade
        }
    }

    // --------------------------------------------------
    public void TakeDamage(bool ignoreInvincibility = false)
    {
        if (isDying) return; // 🔧 FIX: bloqueia dano duplo

        if (isInvincible && !ignoreInvincibility) return;

        isDying = true;

        currentLives--;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.playerHurt);
        UpdateLivesUI();

        if (currentLives <= 0)
        {
            GameOver();
            return;
        }

        StartCoroutine(DamageRoutine());
    }

    private IEnumerator DamageRoutine()
    {
        anim.SetTrigger("Hit");
        controller.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        transform.position = respawnPoint.position;

        StartCoroutine(InvincibilityBlink());

        controller.enabled = true;
        anim.Play("Player_Idle");

        isDying = false; // 🔧 FIX: libera novo dano após respawn
    }

    private IEnumerator InvincibilityBlink()
    {
        isInvincible = true;
        float timer = 0f;

        while (timer < invincibleTime)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(blinkSpeed);
            timer += blinkSpeed;
        }

        sr.enabled = true;
        isInvincible = false;
    }

    // --------------------------------------------------
    public void AddLife(int amount)
    {
        currentLives += amount;
        UpdateLivesUI();
    }

    void UpdateLivesUI()
    {
        if (lifeText != null)
            lifeText.text = "x " + currentLives;
    }

    // --------------------------------------------------
    void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);

        sr.enabled = false;
        controller.enabled = false;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.fallDeath);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // --------------------------------------------------
    public void SetRespawnPoint(Vector3 position)
    {
        respawnPoint.position = position;
    }

    public bool CanTakeDamage()
    {
        return !isInvincible && !isDying; // 🔧 FIX
    }
}
