using UnityEngine;

public class PlayerClimb : MonoBehaviour
{
    public float climbSpeed = 3f;
    private Rigidbody2D rb;
    private bool isClimbing = false;

    private float originalGravity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;
    }

    void Update()
    {
        if (isClimbing)
        {
            float v = Input.GetAxisRaw("Vertical");

            rb.gravityScale = 0;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, v * climbSpeed);
        }
        else
        {
            // volta à gravidade original sem interferir
            rb.gravityScale = originalGravity;
        }
    }

    // chamado por trigger de escada → ativa escalada
    public void SetClimbing(bool state)
    {
        isClimbing = state;

        // quando parar de escalar, zera velocidade vertical
        if (!state)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
        }
    }
}
