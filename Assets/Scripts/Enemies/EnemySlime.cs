using UnityEngine;
using System.Collections;

public class EnemySlime : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public Transform groundCheck;
    public Transform wallCheck;
    public LayerMask groundLayer;
    public float checkRadius = 0.1f;

    [Header("Start Direction")]
    public bool startMovingRight = true;

    [Header("Attack Settings")]
    public float attackCooldown = 1f;

    [HideInInspector] public bool canMove = true;

    private Rigidbody2D rb;
    private bool movingRight;
    private bool canAttack = true;
    private bool inHitStun = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movingRight = startMovingRight;
    }

    public void ResetState()
    {
        canMove = true;
        canAttack = true;
        inHitStun = false;

        movingRight = startMovingRight;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x);
        if (!startMovingRight)
            scale.x *= -1;
        transform.localScale = scale;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    void FixedUpdate()
    {
        if (!canMove || inHitStun || rb == null)
            return;

        if (groundCheck == null || wallCheck == null)
            return;

        rb.linearVelocity = new Vector2(
            movingRight ? speed : -speed,
            rb.linearVelocity.y
        );

        bool noGround = !Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        bool hitWall = Physics2D.OverlapCircle(wallCheck.position, checkRadius, groundLayer);

        if (noGround || hitWall)
            Flip();
    }

    void Flip()
    {
        movingRight = !movingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!canMove || !canAttack) return;

        if (collision.collider.CompareTag("Player"))
        {
            PlayerHealthSystem health = collision.collider.GetComponent<PlayerHealthSystem>();
            if (health == null) return;

            health.TakeDamage();
            StartCoroutine(AttackCooldownRoutine());
        }
    }

    private IEnumerator AttackCooldownRoutine()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    public void OnHitStart()
    {
        inHitStun = true;
    }

    public void OnHitEnd()
    {
        inHitStun = false;
    }
}
