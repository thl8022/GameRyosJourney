using UnityEngine;
using System.Collections;

public class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int baseHealth = 25;
    private int currentHealth;

    [Header("Hit Stun")]
    public float hitStunDuration = 0.2f;

    [Header("Death")]
    public GameObject explosionPrefab;

    [Header("Drops")]
    private GameObject[] possibleDrops;
    private float dropChance;

    [Header("Visual Feedback")]
    public float flashInterval = 0.08f;
    public int flashCount = 4;

    [Header("Final da Fase")]
    [Tooltip("Marque apenas no último inimigo da fase")]
    public bool isFinalEnemy = false;

    private bool initialized = false;
    private bool isDead = false;
    private bool isInHitStun = false;

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer sprite;

    private EnemySlime slime;
    private EnemyVerticalMover vertical;
    private EnemyRespawn respawn;

    // ------------------------------------------------
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();

        slime = GetComponent<EnemySlime>();
        vertical = GetComponent<EnemyVerticalMover>();
    }

    void Start()
    {
        if (!initialized)
            currentHealth = baseHealth;
    }

    // ------------------------------------------------
    public void Initialize(
        int health,
        GameObject[] drops,
        float chance,
        EnemyRespawn respawner
    )
    {
        currentHealth = health;
        possibleDrops = drops;
        dropChance = chance;
        respawn = respawner;

        isDead = false;
        isInHitStun = false;
        initialized = true;
    }

    // ------------------------------------------------
    public void TakeDamage(int damage)
    {
        if (isDead || isInHitStun) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
        else
            StartCoroutine(HitStunRoutine());
    }

    // ------------------------------------------------
    private IEnumerator HitStunRoutine()
    {
        isInHitStun = true;

        if (slime != null) slime.canMove = false;
        if (vertical != null) vertical.canMove = false;

        if (rb != null) rb.linearVelocity = Vector2.zero;

        StartCoroutine(FlashRoutine());

        yield return new WaitForSeconds(hitStunDuration);

        if (isDead) yield break;

        if (slime != null) slime.canMove = true;
        if (vertical != null) vertical.canMove = true;

        isInHitStun = false;
    }

    // ------------------------------------------------
    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        Drop();

        if (respawn != null)
            respawn.NotifyEnemyDeath();

            

        // 🔥 AVISA O LEVEL MANAGER APENAS UMA VEZ
        if (isFinalEnemy && LevelManager.Instance != null)
        {
            Debug.Log("🏁 INIMIGO FINAL DERROTADO");
            LevelManager.Instance.FinalEnemyDefeated();
        }

        Destroy(gameObject);
    }

    // ------------------------------------------------
    private void Drop()
    {
        if (possibleDrops == null || possibleDrops.Length == 0) return;
        if (Random.value > dropChance) return;

        GameObject drop = Instantiate(
            possibleDrops[Random.Range(0, possibleDrops.Length)],
            transform.position,
            Quaternion.identity
        );

        if (respawn != null)
            respawn.RegisterDrop(drop);
    }

    // ------------------------------------------------
    private IEnumerator FlashRoutine()
    {
        if (sprite == null) yield break;

        for (int i = 0; i < flashCount; i++)
        {
            if (isDead) yield break;

            sprite.enabled = false;
            yield return new WaitForSeconds(flashInterval);
            sprite.enabled = true;
            yield return new WaitForSeconds(flashInterval);
        }
    }
}
