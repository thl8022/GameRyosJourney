using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PowerupUI : MonoBehaviour
{
    // ============================
    // SINGLETON (CHAVE DO PROBLEMA)
    // ============================
    public static PowerupUI Instance;

    [Header("UI Elements")]
    public Image iconImage;
    public Image barImage;
    public TextMeshProUGUI timerText;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;

    [Header("Mensagem")]
    public TextMeshProUGUI messageText;
    public float messageDuration = 2.5f;

    private float currentTime;
    private float maxTime;
    private bool isActive = false;
    private bool infinite = false;

    private CanvasGroup canvasGroup;

    // ============================================================
    // AWAKE — REGISTRA O UI GLOBAL (FUNCIONA EM TODAS AS FASES)
    // ============================================================
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        HideInstant();

        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    // ============================================================
    // MENSAGEM (POWERUPS / PORTAL / AVISOS GERAIS)
    // ============================================================
    public void ShowMessage(string msg)
    {
        if (messageText == null) return;

        iconImage.gameObject.SetActive(false);
        barImage.gameObject.SetActive(false);
        timerText.gameObject.SetActive(false);

        StopAllCoroutines();
        StartCoroutine(Fade(1f));

        messageText.text = msg;
        messageText.gameObject.SetActive(true);

        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), messageDuration);
    }

    private void HideMessage()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    // ============================================================
    // POWER-UP HUD (ÍCONE + TEMPO)
    // ============================================================
    public void Show(Sprite icon, float duration)
    {
        if (iconImage == null || barImage == null || timerText == null)
        {
            Debug.LogError("❌ PowerupUI está com referências faltando");
            return;
        }

        iconImage.sprite = icon;
        infinite = (duration <= 0);

        if (infinite)
        {
            isActive = true;
            barImage.gameObject.SetActive(false);
            timerText.text = "∞";
        }
        else
        {
            maxTime = duration;
            currentTime = duration;
            isActive = true;

            barImage.gameObject.SetActive(true);
            barImage.fillAmount = 1f;
            timerText.text = duration.ToString("0.0");
        }

        StopAllCoroutines();
        StartCoroutine(Fade(1f));
    }

    // ============================================================
    // UPDATE — CONTADOR DO POWER-UP
    // ============================================================
    private void Update()
    {
        if (!isActive || infinite)
            return;

        currentTime -= Time.deltaTime;

        barImage.fillAmount = currentTime / maxTime;
        timerText.text = currentTime.ToString("0.0");

        if (currentTime <= 0)
        {
            isActive = false;
            StopAllCoroutines();
            StartCoroutine(Fade(0f));
        }
    }

    // ============================================================
    // FADE
    // ============================================================
    private System.Collections.IEnumerator Fade(float target)
    {
        float start = canvasGroup.alpha;
        float time = 0f;

        while (time < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, target, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = target;
    }

    // ============================================================
    // UTILIDADES
    // ============================================================
    private void HideInstant()
    {
        canvasGroup.alpha = 0f;
        isActive = false;
        infinite = false;
    }

    public void Hide()
    {
        isActive = false;
        infinite = false;
        StopAllCoroutines();
        StartCoroutine(Fade(0f));
    }
}
