using UnityEngine;

public class ItemBase : MonoBehaviour
{
    public float destroyDelay = 0.1f;

    protected virtual void OnPickup(PlayerController player)
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();

            if (player != null)
            {
                OnPickup(player);
                Destroy(gameObject, destroyDelay);
            }
        }
    }
}
