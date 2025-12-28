using UnityEngine;
using System.Collections;

public class EnemyVerticalMover : MonoBehaviour
{
    [Header("Vertical Movement")]
    public float moveUpDistance = 2f;
    public float moveDownDistance = 2f;
    public float speed = 2f;
    public float waitTime = 0.5f;

    [HideInInspector] public bool canMove = true;

    [Header("Attack Settings")]
    public float attackCooldown = 1.5f;

    private bool canAttack = true;
    private bool inHitStun = false; // 🔑 NOVO

    private Vector3 startPosition;
    private Vector3 topPosition;
    private Vector3 bottomPosition;
    private Vector3 targetPosition;
    private bool waiting = false;

    // ------------------------------------------------
    // START (RESPAWN SAFE)
    // ------------------------------------------------
    void Start()
    {
        ResetState();
    }

    // ------------------------------------------------
    // UPDATE
    // ------------------------------------------------
    void Update()
    {
        if (!canMove || waiting || inHitStun) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            StartCoroutine(WaitAndSwitch());
        }
    }

    // ------------------------------------------------
    // MOVEMENT LOGIC
    // ------------------------------------------------
    private IEnumerator WaitAndSwitch()
    {
        waiting = true;
        yield return new WaitForSeconds(waitTime);

        targetPosition = (targetPosition == topPosition)
            ? bottomPosition
            : topPosition;

        waiting = false;
    }

    // ------------------------------------------------
    // ATAQUE
    // ------------------------------------------------
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!canMove || !canAttack || inHitStun) return;

        if (collision.CompareTag("Player"))
        {
            PlayerHealthSystem health = collision.GetComponent<PlayerHealthSystem>();
            if (health == null) return;

            canAttack = false;
            health.TakeDamage();
            StartCoroutine(AttackCooldown());
        }
    }

    private IEnumerator AttackCooldown()
    {
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    // ------------------------------------------------
    // HIT STUN (CHAMADO PELO EnemyBase)
    // ------------------------------------------------
    public void OnHitStart()
    {
        inHitStun = true;
    }

    public void OnHitEnd()
    {
        inHitStun = false;
    }

    // ------------------------------------------------
    // CONFIGURAÇÃO DINÂMICA (RESPAWN / DIFICULDADE)
    // ------------------------------------------------
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    // ------------------------------------------------
    // RESET (START E RESPAWN)
    // ------------------------------------------------
    public void ResetState()
    {
        canMove = true;
        canAttack = true;
        waiting = false;
        inHitStun = false;

        startPosition = transform.position;

        topPosition = startPosition + Vector3.up * moveUpDistance;
        bottomPosition = startPosition + Vector3.down * moveDownDistance;

        targetPosition = topPosition;
    }
}
