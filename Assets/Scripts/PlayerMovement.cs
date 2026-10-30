
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 13f;

    [Header("Dash")]
    public float dashDistance = 3f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 5f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int jumpsRemaining = 0;
    private bool isDead = false;

    private bool isDashing = false;
    private float dashTimer = 0f;
    private float dashSpeed;
    private float dashDirection;

    private float nextDashTime = 0f;

    // Checkpoint
    private Checkpoint nearbyCheckpoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError("Falta um componente no Player!");
        }
    }

    void Update()
    {
        if (isDead || isDashing)
            return;

        // Ativar checkpoint com E
        if (Input.GetKeyDown(KeyCode.E) && nearbyCheckpoint != null)
        {
            nearbyCheckpoint.ActivateCheckpoint();
        }

        float move = 0f;

        if (Input.GetKey(KeyCode.A))
            move = -1f;

        if (Input.GetKey(KeyCode.D))
            move = 1f;

        rb.linearVelocity = new Vector2(
            move * speed,
            rb.linearVelocity.y
        );

        animator.SetFloat("Speed", Mathf.Abs(move));

        if (move < 0)
            spriteRenderer.flipX = true;
        else if (move > 0)
            spriteRenderer.flipX = false;

        // Salto duplo
        if (Input.GetKeyDown(KeyCode.Space) && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x, 0f
            );

            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            jumpsRemaining--;
        }

        // Receber dano
        if (Input.GetKeyDown(KeyCode.H))
            TakeDamage();

        // Morrer
        if (Input.GetKeyDown(KeyCode.K))
            Die();

        // Dash com Enter
        if (Input.GetKeyDown(KeyCode.Return))
            StartDash();
    }

    void FixedUpdate()
    {
        if (!isDashing)
            return;

        rb.linearVelocity = new Vector2(
            dashDirection * dashSpeed,
            0f
        );

        dashTimer -= Time.fixedDeltaTime;

        if (dashTimer <= 0f)
        {
            isDashing = false;

            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }
    }

    void StartDash()
    {
        if (isDead || isDashing)
            return;

        if (Time.time < nextDashTime)
            return;

        dashDirection = spriteRenderer.flipX ? -1f : 1f;

        dashSpeed = dashDistance / dashDuration;

        dashTimer = dashDuration;
        isDashing = true;

        nextDashTime = Time.time + dashCooldown;
    }

    public void TakeDamage()
    {
        if (isDead || isDashing)
            return;

        animator.SetTrigger("Hurt");
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isDashing = false;

        rb.linearVelocity = Vector2.zero;

        animator.SetTrigger("Death");
    }

    // Jogador entrou na zona do checkpoint
    public void EnterCheckpoint(Checkpoint checkpoint)
    {
        nearbyCheckpoint = checkpoint;
        Debug.Log("Carrega em E para ativar o checkpoint!");
    }

    // Jogador saiu da zona do checkpoint
    public void ExitCheckpoint(Checkpoint checkpoint)
    {
        if (nearbyCheckpoint == checkpoint)
            nearbyCheckpoint = null;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = 2;
        }
    }
}
