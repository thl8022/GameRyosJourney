using UnityEngine;

public class Portal1 : MonoBehaviour
{
    public UIManager uiManager;
    private bool isPlayerNear;
    private PlayerHealthSystem playerHealth;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = true;

        // 🔥 pega referência do sistema de vida
        playerHealth = other.GetComponent<PlayerHealthSystem>();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerNear = false;
        playerHealth = null;
    }

    void Update()
    {
        if (!isPlayerNear) return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log("PORTAL ATIVADO");

            // ✅ SALVA AS VIDAS PARA A PRÓXIMA FASE
            if (playerHealth != null)
            {
                PlayerPrefs.SetInt("Lives", playerHealth.CurrentLives);
                Debug.Log("💾 Vidas salvas: " + playerHealth.CurrentLives);
            }

            // ✅ MANTÉM SEU FLUXO ATUAL
            uiManager.ShowLevelComplete();
        }
    }
}
