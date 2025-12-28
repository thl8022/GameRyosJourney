using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool activated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated) return;

        if (!collision.CompareTag("Player"))
            return;

        PlayerHealthSystem health = collision.GetComponent<PlayerHealthSystem>();
        if (health == null)
            return;

        // Salva a posição
        health.SetRespawnPoint(transform.position);

        activated = true;

        // Feedback de debug
        Debug.Log($"Checkpoint ativado em {transform.position}");

    
    }
}
