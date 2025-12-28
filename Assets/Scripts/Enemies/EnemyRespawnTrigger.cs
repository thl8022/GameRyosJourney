using UnityEngine;

public class EnemyRespawnTrigger : MonoBehaviour
{
    public EnemyRespawn respawner;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        if (respawner != null)
            respawner.TryRespawn();
    }
}
