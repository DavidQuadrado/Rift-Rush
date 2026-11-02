using System.Collections;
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

    [Header("Morte / Respawn")]
    [Tooltip("Tempo (segundos) entre morrer e renascer")]
    public float respawnDelay = 1f;
    [Tooltip("Velocidade da animação de morte (1 = normal, 2 = duas vezes mais rápida)")]
    public float velocidadeAnimacaoMorte = 2f;

    [Header("Vida")]
    public int vidaMaxima = 3;
    public int vida = 3;

    [Header("Baterias")]
    public int baterias = 0;

    [Header("Texto no ecrã")]
    [Tooltip("Texto simples de teste. Desliga quando usares o HUD com Canvas.")]
    public bool mostrarTextoSimples = false;
    public int tamanhoTexto = 32;
    public Color corTexto = Color.white;

    private string mensagem = "";
    private float mensagemAte = 0f;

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

    // Posição inicial (usada se ainda não houver checkpoint ativo)
    private Vector3 startPosition;

    // Posição onde morreu (o boneco fica preso aqui durante a animação)
    private Vector3 deathPosition;
    private RigidbodyType2D originalBodyType;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError("Falta um componente no Player!");
        }

        startPosition = transform.position;
        vida = vidaMaxima;

        // Limpa checkpoints de uma partida anterior
        Checkpoint.existeCheckpointAtivo = false;
    }

    void Update()
    {
        // Adicionar 1 bateria com a tecla + (teclado normal ou numérico)
        if (Input.inputString.Contains("+"))
            AdicionarBaterias(1);

        if (isDead || isDashing)
            return;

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

        vida--;

        if (vida <= 0)
        {
            vida = 0;
            Die();
            return;
        }

        animator.SetTrigger("Hurt");
    }

    // ---------- Baterias ----------

    public void AdicionarBaterias(int quantidade)
    {
        baterias += quantidade;
    }

    // Tenta gastar baterias. Devolve true se tinha que chegue.
    public bool GastarBaterias(int quantidade)
    {
        if (baterias < quantidade)
            return false;

        baterias -= quantidade;
        return true;
    }

    // ---------- Texto no ecrã ----------

    public void MostrarMensagem(string texto, float segundos = 2f)
    {
        mensagem = texto;
        mensagemAte = Time.time + segundos;
    }

    // ---------- Informação para o HUD ----------

    // 0 = dash pronto, 1 = acabou de ser usado
    public float DashCooldownFracao
    {
        get { return dashCooldown <= 0f ? 0f : Mathf.Clamp01((nextDashTime - Time.time) / dashCooldown); }
    }

    public float DashSegundosRestantes
    {
        get { return Mathf.Max(0f, nextDashTime - Time.time); }
    }

    // true enquanto ainda há salto disponível (volta a true ao tocar no chão)
    public bool DoubleJumpDisponivel
    {
        get { return jumpsRemaining > 0; }
    }

    // Usado pelo HUD: devolve a mensagem atual, ou "" se já expirou
    public string MensagemAtual
    {
        get { return Time.time < mensagemAte ? mensagem : ""; }
    }

    void OnGUI()
    {
        if (!mostrarTextoSimples)
            return;

        GUIStyle estilo = new GUIStyle(GUI.skin.label);
        estilo.fontSize = tamanhoTexto;
        estilo.fontStyle = FontStyle.Bold;
        estilo.normal.textColor = corTexto;

        GUIStyle sombra = new GUIStyle(estilo);
        sombra.normal.textColor = Color.black;

        string hud = "Vida: " + vida + " / " + vidaMaxima + "\nBaterias: " + baterias;
        Rect r = new Rect(20, 20, 600, tamanhoTexto * 3);
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), hud, sombra);
        GUI.Label(r, hud, estilo);

        if (Time.time < mensagemAte)
        {
            GUIStyle centro = new GUIStyle(estilo);
            centro.alignment = TextAnchor.MiddleCenter;
            centro.normal.textColor = Color.yellow;
            GUIStyle centroSombra = new GUIStyle(centro);
            centroSombra.normal.textColor = Color.black;

            Rect m = new Rect(0, Screen.height * 0.2f, Screen.width, tamanhoTexto * 2);
            GUI.Label(new Rect(m.x + 2, m.y + 2, m.width, m.height), mensagem, centroSombra);
            GUI.Label(m, mensagem, centro);
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isDashing = false;

        // Congela o boneco onde morreu (não sobe, não cai, não é empurrado)
        deathPosition = transform.position;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        originalBodyType = rb.bodyType;
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Animação de morte mais rápida
        animator.speed = velocidadeAnimacaoMorte;
        animator.SetFloat("Speed", 0f);
        animator.SetTrigger("Death");

        StartCoroutine(RespawnAfterDelay());
    }

    // Corre depois das animações: se a animação tentar mover o boneco, volta a pô-lo no sítio
    void LateUpdate()
    {
        if (isDead)
            transform.position = deathPosition;
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        Respawn();
    }

    void Respawn()
    {
        // Vai para o último checkpoint, ou para o início do nível
        transform.position = Checkpoint.existeCheckpointAtivo
            ? Checkpoint.ultimaPosicaoRespawn
            : startPosition;

        // Volta a ligar a física
        rb.bodyType = originalBodyType;
        rb.linearVelocity = Vector2.zero;

        // Volta a pôr o Animator no estado inicial (Idle) e à velocidade normal
        animator.speed = 1f;
        animator.Rebind();
        animator.Update(0f);

        jumpsRemaining = 0;
        vida = vidaMaxima;
        isDead = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = 2;
        }
    }
}