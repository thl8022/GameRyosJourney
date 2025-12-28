using UnityEngine;
using System.Collections.Generic;

public class EnemyRespawn : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject enemyPrefab;

    [Header("Spawn")]
    public Transform spawnPoint;

    [Header("Difficulty")]
    public int overrideHealth = 50;
    public float overrideSpeed = 2.5f;
    public Color enemyColor = Color.white;

    [Header("Drops")]
    public GameObject[] drops;
    [Range(0f, 1f)]
    public float dropChance = 1f;

    private GameObject currentEnemy;
    private bool enemyDead = true;

    private readonly List<GameObject> spawnedDrops = new();

    void Awake()
    {
        if (spawnPoint == null)
            spawnPoint = transform;
    }

    void Start()
    {
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        if (!enemyDead) return;

        ClearDrops();

        currentEnemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        EnemyBase enemy = currentEnemy.GetComponent<EnemyBase>();
        if (enemy == null)
        {
            Debug.LogError("[EnemyRespawn] EnemyBase não encontrado.");
            Destroy(currentEnemy);
            return;
        }

        enemy.Initialize(
            overrideHealth,
            drops,
            dropChance,
            this
        );

        EnemySlime slime = currentEnemy.GetComponent<EnemySlime>();
        if (slime != null)
            slime.speed = overrideSpeed;

        EnemyVerticalMover vertical = currentEnemy.GetComponent<EnemyVerticalMover>();
        if (vertical != null)
            vertical.SetSpeed(overrideSpeed);

        SpriteRenderer sr = currentEnemy.GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = enemyColor;

        enemyDead = false;

        Debug.Log($"[EnemyRespawn] SPAWN | HP={overrideHealth} | Speed={overrideSpeed}");
    }

    public void NotifyEnemyDeath()
    {
        enemyDead = true;
        currentEnemy = null;
    }

    // 🔁 Se quiser respawn manual no futuro
    public void TryRespawn()
    {
        if (enemyDead)
            SpawnEnemy();
    }

    // ---------------- DROPS ----------------
    public void RegisterDrop(GameObject drop)
    {
        if (drop != null)
            spawnedDrops.Add(drop);
    }

    void ClearDrops()
    {
        foreach (var drop in spawnedDrops)
            if (drop != null)
                Destroy(drop);

        spawnedDrops.Clear();
    }
}
