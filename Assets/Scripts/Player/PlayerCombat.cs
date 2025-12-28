using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public int attackDamage = 25;
    public float attackRate = 2f;
    public LayerMask enemyLayers;

    [Header("Attack Timing")]
    public float hitDelay = 0.08f; // ⏱ tempo até o golpe conectar

    private float nextAttackTime = 0f;

    private Animator animator;
    private PlayerController playerController;

    private bool isAttacking = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (Time.time >= nextAttackTime && !isAttacking)
        {
            if (Input.GetKeyDown(KeyCode.Z))
            {
                StartCoroutine(AttackRoutine());
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.swordSlash);
        animator.SetTrigger("Attack");

        // ⏱ espera o frame certo do golpe
        yield return new WaitForSeconds(hitDelay);

        ApplyDamage();

        isAttacking = false;
    }

    private void ApplyDamage()
    {
        int direction = playerController.facingDirection;
        Vector3 offset = Vector3.right * direction * attackRange * 0.6f;
        Vector3 attackPos = attackPoint.position + offset;

        Collider2D[] hitEnemies =
            Physics2D.OverlapCircleAll(attackPos, attackRange, enemyLayers);

        HashSet<EnemyBase> damagedEnemies = new HashSet<EnemyBase>();

        foreach (Collider2D col in hitEnemies)
        {
            if (col.TryGetComponent(out EnemyBase enemy))
            {
                if (damagedEnemies.Contains(enemy)) continue;

                AudioManager.Instance.PlaySFX(AudioManager.Instance.hitEnemy);
                enemy.TakeDamage(attackDamage);
                damagedEnemies.Add(enemy);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
