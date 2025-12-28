using UnityEngine;
using TMPro;
using System.Collections;

public class SignHint : MonoBehaviour
{
    [Header("Hint Text")]
    [TextArea(3, 6)]
    public string hintText;

    [Header("Arrow Icon (da placa)")]
    public GameObject arrowIcon;
    public float arrowBlinkSpeed = 0.6f;

    private GameObject hintPanel;
    private TextMeshProUGUI hintLabel;

    private bool playerInRange = false;
    private Coroutine arrowRoutine;

    void Start()
    {
        FindHintUI();

        if (arrowIcon != null)
            arrowIcon.SetActive(false);
    }

    // 🔍 BUSCA ROBUSTA — encontra UI mesmo DESATIVADA
    void FindHintUI()
    {
        Canvas[] canvases = FindObjectsOfType<Canvas>(true);

        foreach (Canvas c in canvases)
        {
            Transform panel = c.transform.Find("HintPanel");
            if (panel != null)
            {
                hintPanel = panel.gameObject;
                hintLabel = hintPanel.GetComponentInChildren<TextMeshProUGUI>(true);
                hintPanel.SetActive(false);
                return;
            }
        }

        Debug.LogError("❌ HintPanel não encontrado em nenhum Canvas da cena!");
    }

    void Update()
    {
        if (!playerInRange) return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            ToggleHint();
    }

    void ToggleHint()
    {
        if (hintPanel == null || hintLabel == null) return;

        bool isActive = hintPanel.activeSelf;
        hintPanel.SetActive(!isActive);

        if (!isActive)
            hintLabel.text = hintText;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        playerInRange = true;

        if (arrowIcon != null)
        {
            arrowIcon.SetActive(true);
            arrowRoutine = StartCoroutine(ArrowBlink());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        playerInRange = false;

        if (hintPanel != null)
            hintPanel.SetActive(false);

        if (arrowIcon != null)
        {
            if (arrowRoutine != null)
                StopCoroutine(arrowRoutine);

            arrowIcon.SetActive(false);
        }
    }

    IEnumerator ArrowBlink()
    {
        while (true)
        {
            arrowIcon.SetActive(!arrowIcon.activeSelf);
            yield return new WaitForSeconds(arrowBlinkSpeed);
        }
    }
}
