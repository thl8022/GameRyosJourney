using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimento")]
    public float baseMoveSpeed = 5f;
    private float moveSpeed;

    [Header("Pulo")]
    public float jumpForce = 8f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.07f;
    public LayerMask groundLayer;

    [Header("Sistema de Pulos")]
    public int baseMaxJumps = 1;

    [HideInInspector] public int facingDirection = 1;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int jumpCount = 0;
    private bool isGrounded = false;

    // ================================================================
    // DOUBLE JUMP (CONTROLE DEFINITIVO)
    // ================================================================
    private bool doubleJumpActive;
    private bool doubleJumpInfinite;
    private float doubleJumpTimer;

    // ================================================================
    // SPEED BOOST (CONTROLE DEFINITIVO)
    // ================================================================
    private bool speedBoostActive;
    private bool speedInfinite;
    private float speedTimer;
    private float speedBonus;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        moveSpeed = baseMoveSpeed;
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
        UpdateAnimations();
        UpdateDirection();
        UpdatePowerUps();
    }

    // ================================================================
    // MOVIMENTO
    // ================================================================
    void HandleMovement()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    // ================================================================
    // PULO
    // ================================================================
    void HandleJump()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (isGrounded && !Input.GetButton("Jump"))
            jumpCount = 0;

        int maxJumps = doubleJumpActive ? 2 : baseMaxJumps;

        if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;

            AudioManager.Instance.PlaySFX(AudioManager.Instance.jumpSound);
        }
    }

    // ================================================================
    // ANIMAÇÕES / DIREÇÃO
    // ================================================================
    void UpdateAnimations()
    {
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void UpdateDirection()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
            facingDirection = 1;
        }
        else if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
            facingDirection = -1;
        }
    }

    // ================================================================
    // UPDATE DOS POWER-UPS
    // ================================================================
    void UpdatePowerUps()
    {
        // DOUBLE JUMP TEMPORÁRIO
        if (doubleJumpActive && !doubleJumpInfinite)
        {
            doubleJumpTimer -= Time.deltaTime;
            if (doubleJumpTimer <= 0f)
                doubleJumpActive = false;
        }

        // SPEED TEMPORÁRIO
        if (speedBoostActive && !speedInfinite)
        {
            speedTimer -= Time.deltaTime;
            if (speedTimer <= 0f)
            {
                speedBoostActive = false;
                moveSpeed = baseMoveSpeed;
            }
        }
    }

    // ================================================================
    // POWER-UP: DOUBLE JUMP
    // ================================================================
    public void EnableDoubleJump(float duration)
    {
        bool infinite = duration <= 0f;

        // ❌ Já é infinito → ignora temporário
        if (doubleJumpInfinite && !infinite)
            return;

        // ✅ Novo infinito sobrescreve tudo
        if (infinite)
        {
            doubleJumpActive = true;
            doubleJumpInfinite = true;
            doubleJumpTimer = -1f;
            return;
        }

        // ❌ Temporário menor que o atual → ignora
        if (!doubleJumpInfinite && doubleJumpActive && doubleJumpTimer > duration)
            return;

        // ✅ Aplica temporário
        doubleJumpActive = true;
        doubleJumpInfinite = false;
        doubleJumpTimer = duration;
    }

    // ================================================================
    // POWER-UP: SPEED BOOST
    // ================================================================
    public void AddSpeed(float extraSpeed, float duration)
    {
        bool infinite = duration <= 0f;

        // ❌ Já é infinito → ignora temporário
        if (speedInfinite && !infinite)
            return;

        // Remove bônus antigo
        if (speedBoostActive)
            moveSpeed = baseMoveSpeed;

        // ✅ Novo infinito
        if (infinite)
        {
            speedBoostActive = true;
            speedInfinite = true;
            speedBonus = extraSpeed;
            moveSpeed = baseMoveSpeed + speedBonus;
            return;
        }

        // ❌ Temporário menor
        if (!speedInfinite && speedBoostActive && speedTimer > duration)
            return;

        // ✅ Aplica temporário
        speedBoostActive = true;
        speedInfinite = false;
        speedBonus = extraSpeed;
        speedTimer = duration;
        moveSpeed = baseMoveSpeed + speedBonus;
    }
}
