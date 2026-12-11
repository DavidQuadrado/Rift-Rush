// =====================================================================
//  SCRIPT PlayerMovement
// =====================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D))][RequireComponent(typeof(Animator))][RequireComponent(typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Aparência")]
    [FormerlySerializedAs("spriteOlhaParaEsquerda")]
    [Tooltip("Liga se o sprite estiver desenhado a olhar para a ESQUERDA")]
    public bool spriteFacesLeft = false;

    [FormerlySerializedAs("paramVelocidade")]
    [Header("Nomes dos parâmetros no Animator")]
    [Tooltip("Parâmetro Float com a velocidade (andar / parado)")]
    public string speedParam = "Speed";
    [FormerlySerializedAs("triggerDano")]
    [Tooltip("Trigger da animação de dano")]
    public string hurtTrigger = "Hurt";
    [FormerlySerializedAs("triggerDano2")]
    [Tooltip("Trigger da 2.ª animação de dano (opcional, ex.: quando fica com a última vida)")]
    public string hurtTrigger2 = "Hurt2";
    [FormerlySerializedAs("dano2NaUltimaVida")]
    [Tooltip("Ligado = usa a 2.ª animação de dano quando fica só com 1 vida. Desligado = alterna entre as duas.")]
    public bool useHurt2OnLastLife = true;
    [FormerlySerializedAs("triggerMorte")]
    [Tooltip("Trigger da animação de morte")]
    public string deathTrigger = "Death";
    [FormerlySerializedAs("triggerSalto")]
    [Tooltip("Trigger do salto (usado no 1.º salto e no salto duplo)")]
    public string jumpTrigger = "Jump";
    [FormerlySerializedAs("estadoSalto")]
    [Tooltip("Nome do ESTADO de salto no Animator (para recomeçar a animação no salto duplo)")]
    public string jumpState = "Jump";
    [FormerlySerializedAs("triggerDash")]
    [Tooltip("Trigger do dash")]
    public string dashTrigger = "Dash";
    [FormerlySerializedAs("estadoDash")]
    [Tooltip("Nome do ESTADO de dash no Animator. O dash começa logo, mesmo a meio de outra animação (ex.: salto).")]
    public string dashState = "Dash";
    [FormerlySerializedAs("paramNoChao")]
    [Tooltip("Parâmetro Bool (opcional): true quando está no chão")]
    public string groundedParam = "Grounded";

    [FormerlySerializedAs("acaoMover")]
    [Header("Controlos (Input System)")]
    [Tooltip("Ação de movimento (Vector2). Se vazio, usa 'Player/Move' das Project-wide Actions")]
    public InputActionReference moveActionRef;
    [FormerlySerializedAs("acaoSaltar")]
    [Tooltip("Ação de salto (Button). Se vazio, usa 'Player/Jump' das Project-wide Actions")]
    public InputActionReference jumpActionRef;
    [FormerlySerializedAs("acaoDash")]
    [Tooltip("Ação de dash (Button). Se vazio, usa 'Player/Dash' das Project-wide Actions")]
    public InputActionReference dashActionRef;
    [FormerlySerializedAs("zonaMorta")]
    [Tooltip("Abaixo deste valor o analógico conta como parado")]
    [Range(0f, 0.9f)] public float deadZone = 0.2f;

    [Header("Movimento")]
    public float speed = 5f;
    public float jumpForce = 13f;
    [FormerlySerializedAs("numeroSaltos")]
    [Tooltip("Quantos saltos pode dar antes de tocar no chão (2 = salto duplo)")]
    public int maxJumps = 2;
    [FormerlySerializedAs("tagChao")]
    [Tooltip("Tag dos objetos que contam como chão")]
    public string groundTag = "Ground";
    [FormerlySerializedAs("tagArmadilha")]
    [Tooltip("Tag das armadilhas: tocar num objeto com esta tag mata o jogador logo")]
    public string trapTag = "Trap";

    [FormerlySerializedAs("podeSaltoDuplo")]
    [Header("Habilidades (podem ser dadas por itens Key)")]
    [Tooltip("Desliga para o jogador começar SEM salto duplo e o ganhar com um item")]
    public bool canDoubleJump = true;
    [FormerlySerializedAs("podeDash")]
    [Tooltip("Desliga para o jogador começar SEM dash e o ganhar com um item")]
    public bool canDash = true;

    [Header("Dash")]
    public float dashDistance = 3f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 5f;
    [FormerlySerializedAs("invencivelNoDash")]
    [Tooltip("Durante o dash o jogador não leva dano")]
    public bool invincibleWhileDashing = true;

    [Header("Damage")]
    [Tooltip("Segundos de proteção")]
    public float invincibilityAfterHit = 0.5f;

    [FormerlySerializedAs("semAtritoNasParedes")]
    [Header("Paredes")]
    [Tooltip("Ligado = o collider do jogador não tem atrito, por isso não fica agarrado às paredes quando andas contra elas")]
    public bool noWallFriction = true;

    [Header("Morte / Respawn")]
    [Tooltip("Tempo (segundos) para renascer")]
    public float respawnDelay = 1f;
    [FormerlySerializedAs("velocidadeAnimacaoMorte")]
    [Tooltip("Velocidade da animação de morte (1 = normal, 2 = duas vezes mais rápida)")]
    public float deathAnimationSpeed = 2f;

    [FormerlySerializedAs("vidaMaxima")]
    [Header("Vida")]
    public int maxHealth = 3;
    [FormerlySerializedAs("vida")]
    public int health = 3;

    [FormerlySerializedAs("baterias")]
    [Header("Baterias")]
    public int batteries = 0;

    // =========================== Variáveis ===========================

    private string message = "";
    private float messageUntil = 0f;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int jumpsRemaining = 0;
    private bool isDead = false;
    private float invincibleUntil = 0f;
    private bool facingLeft = false;

    private bool isDashing = false;
    private bool somNoChao = false;
    private float dashTimer = 0f;
    private float dashSpeed;
    private float dashDirection;
    private float nextDashTime = 0f;

    private bool hasSpeedParam, hasHurtTrigger, hasHurtTrigger2, hasDeathTrigger, hasJumpTrigger, hasDashTrigger, hasGroundedParam;
    private bool lastHurtWas2 = false;

    private Vector3 startPosition; // spawn inicial

    private Vector3 deathPosition;
    private RigidbodyType2D originalBodyType;

    // =========================== Input System ===========================

    void OnEnable()
    {
        moveAction = GetAction(moveActionRef, Controls.MOVE);
        jumpAction = GetAction(jumpActionRef, Controls.JUMP);
        dashAction = GetAction(dashActionRef, Controls.DASH);

        // "?." só ativa quando aivar a habilidade
        moveAction?.Enable();
        jumpAction?.Enable();
        dashAction?.Enable();
    }

    InputAction GetAction(InputActionReference reference, string targetName) // encontra a ação do Input Actions
    {
        if (reference != null && reference.action != null)
            return reference.action;

        return InputSystem.actions != null
            ? InputSystem.actions.FindAction(targetName, false)
            : null;
    }

    public string DashKeyName
    {
        get
        {
            InputAction action = dashAction ?? GetAction(dashActionRef, Controls.DASH);
            if (action == null)
                return "?";

            // Procura a tecla do Dash
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (action.bindings[i].effectivePath.StartsWith("<Keyboard>"))
                    return action.GetBindingDisplayString(i);
            }
            return action.GetBindingDisplayString();
        }
    }

    // =========================== Eventos ===========================

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (noWallFriction) // faz o jogador nao se agarrar ás paredes
        {
            PhysicsMaterial2D noFriction = new PhysicsMaterial2D("SemAtrito") { friction = 0f, bounciness = 0f };
            foreach (Collider2D c in GetComponents<Collider2D>())
                c.sharedMaterial = noFriction;
        }

        hasSpeedParam    = FindParameter(ref speedParam, "Speed", "speed", "Velocidade");
        hasHurtTrigger   = FindParameter(ref hurtTrigger, "Hurt", "hurt", "Dano");
        hasHurtTrigger2  = FindParameter(ref hurtTrigger2, "Hurt2", "Hurt_2", "hurt2");
        hasDeathTrigger  = FindParameter(ref deathTrigger, "Death", "death", "Morte");
        hasJumpTrigger   = FindParameter(ref jumpTrigger, "Jump", "jump", "Salto");
        hasDashTrigger   = FindParameter(ref dashTrigger, "Dash", "dash");
        hasGroundedParam = FindParameter(ref groundedParam, "Grounded", "IsGrounded", "NoChao");

        UpdateFacing();

        startPosition = transform.position; //  renasce no ponto inicial 
        health = maxHealth;                   // começa com a vida cheia - 3 vidas

        // Limpa checkpoints dos outros niveis
        Checkpoint.existeCheckpointAtivo = false;
    }

    void Update()
    {
        // Som das rodas do skate
        Sons.Loop(this, Sons.SKATE_LOOP,
                  !isDead && !isDashing && somNoChao && Mathf.Abs(rb.linearVelocity.x) > 0.5f, Sons.volumeSkate);

        if (isDead || isDashing)
            return;

        float move = 0f;

        // Move 1 unidade para a esq e para a dir
        if (moveAction != null)
        {
            move = Mathf.Clamp(moveAction.ReadValue<Vector2>().x, -1f, 1f);
            if (Mathf.Abs(move) < deadZone)
                move = 0f;
        }

        // Muda só a velocidade horizontal
        rb.linearVelocity = new Vector2(
            move * speed,
            rb.linearVelocity.y
        );

        // Animator: 0 = parado, 1 = a andar
        if (hasSpeedParam)
            animator.SetFloat(speedParam, Mathf.Abs(move));

        // Vira para o player para o lado do movimento
        if (move < 0)
            facingLeft = true;
        else if (move > 0)
            facingLeft = false;
        UpdateFacing();

        // Salto Duplo
        if (jumpAction != null && jumpAction.WasPressedThisFrame() && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x, 0f
            );

            // Aplica um Impulso para cima
            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            // Animação jump
            bool firstJump = jumpsRemaining == AllowedJumps();
            AnimateJump();
            Sons.Tocar(firstJump ? Sons.SALTO : Sons.SALTO_DUPLO);

            jumpsRemaining--;
            SetGrounded(false);
        }

        // Dash
        if (dashAction != null && dashAction.WasPressedThisFrame())
            StartDash();
    }

    // Física do dash: durante o dash anda a velocidade fixa na horizontal e não cai
    void FixedUpdate()
    {
        if (!isDashing)
            return;

        rb.linearVelocity = new Vector2(dashDirection * dashSpeed,0f); // faz o dash  e  para o jogador no eixo do Y

        dashTimer -= Time.fixedDeltaTime; // cooldown do dash

        if (dashTimer <= 0f)
        {
            isDashing = false;

            rb.linearVelocity = new Vector2(0f,rb.linearVelocity.y);
        }
    }

    // =========================== Animações ===========================

    void UpdateFacing()
    {
        spriteRenderer.flipX = facingLeft != spriteFacesLeft;
    }

    bool HasParameter(string targetName) // true se existir o parametro no Animator
    {
        if (string.IsNullOrEmpty(targetName) || animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.name == targetName)
                return true;
        }
        return false;
    }

    bool FindParameter(ref string targetName, params string[] alternatives) // encontra o Trigger do Animator
    {
        if (HasParameter(targetName))
            return true;

        foreach (string alt in alternatives)
        {
            if (HasParameter(alt))
            {
                targetName = alt;
                return true;
            }
        }
        return false;
    }

    // =========================== Limpeza e Animação dos Saltos ===========================

    void ClearJumpTriggers()
    {
        if (hasJumpTrigger) animator.ResetTrigger(jumpTrigger);
    }

    void AnimateJump()
    {
        AnimatorStateInfo current = animator.GetCurrentAnimatorStateInfo(0);
        if (!string.IsNullOrEmpty(jumpState) && current.IsName(jumpState))
        {
            animator.Play(current.fullPathHash, 0, 0f);
            if (hasJumpTrigger) animator.ResetTrigger(jumpTrigger);
        }
        else if (hasJumpTrigger)
        {
            animator.SetTrigger(jumpTrigger);
        }
    }

    // =========================== Salto e Dash ===========================

    int AllowedJumps()
    {
        return canDoubleJump ? Mathf.Max(1, maxJumps) : 1;
    }

    void StartDash()
    {
        if (isDead || isDashing || !canDash)
            return;

        if (Time.time < nextDashTime) // dash em cooldown
            return;

        dashDirection = facingLeft ? -1f : 1f;   // aplica o dash na direção do player

        dashSpeed = dashDistance / dashDuration;

        dashTimer = dashDuration;
        isDashing = true;

        nextDashTime = Time.time + dashCooldown;   // aplica o cooldown

        AnimateDash();
        Sons.Tocar(Sons.DASH);
    }

    void AnimateDash() // Dash tem prioridade em todo o jogo
    {
        ClearJumpTriggers(); // limpa o salto

        int hashDash = Animator.StringToHash(dashState);
        if (!string.IsNullOrEmpty(dashState) && animator.HasState(0, hashDash))
        {
            animator.Play(hashDash, 0, 0f);
            if (hasDashTrigger) animator.ResetTrigger(dashTrigger);
        }
        else if (hasDashTrigger)
        {
            animator.SetTrigger(dashTrigger);
        }
    }

    void SetGrounded(bool value) // devolve verdade se está no chao
    {
        somNoChao = value;
        if (hasGroundedParam)
            animator.SetBool(groundedParam, value);
    }

    // =========================== Dano e Morte ===========================

    public void TakeDamage() // causado apenas pelos lasers
    {
        if (isDead)
            return;

        // Nao leva dano no Dash
        if (isDashing && invincibleWhileDashing)
            return;

        // Leva dano entra em estado invencivel
        if (Time.time < invincibleUntil)
            return;
        invincibleUntil = Time.time + invincibilityAfterHit;

        health--;

        if (health <= 0)
        {
            health = 0;
            Die();
            return;
        }

        Sons.Tocar(Sons.DANO);

        bool useHurt2;
        if (!hasHurtTrigger2) useHurt2 = false;
        else if (!hasHurtTrigger) useHurt2 = true;
        else if (useHurt2OnLastLife) useHurt2 = health == 1;
        else useHurt2 = !lastHurtWas2;
        lastHurtWas2 = useHurt2;

        if (useHurt2)
            animator.SetTrigger(hurtTrigger2);
        else if (hasHurtTrigger)
            animator.SetTrigger(hurtTrigger);
    }

    // =========================== Baterias ===========================

    public void AddBatteries(int amount)
    {
        batteries += amount;
    }

    public bool SpendBatteries(int amount)
    {
        if (batteries < amount)
            return false;

        batteries -= amount;
        return true;
    }

    // =========================== Texto no ecrã ===========================

    public void ShowMessage(string text, float seconds = 2f)
    {
        message = text;
        messageUntil = Time.time + seconds;
    }

    // =========================== Informação para o HUD ===========================

    public float DashCooldownFraction
    {
        get { return dashCooldown <= 0f ? 0f : Mathf.Clamp01((nextDashTime - Time.time) / dashCooldown); }
    }

    public float DashSecondsRemaining
    {
        get { return Mathf.Max(0f, nextDashTime - Time.time); }
    }

    public bool IsDashing { get { return isDashing; } }
    public bool IsDead { get { return isDead; } }

    public bool DoubleJumpAvailable // verdadeiro quando ainda tem saltos
    {
        get { return canDoubleJump && jumpsRemaining > 0; }
    }

    // ---------- Habilidades (usado pelos itens Key) ----------

    public void UnlockDoubleJump()
    {
        if (canDoubleJump) return;
        canDoubleJump = true;
        jumpsRemaining += Mathf.Max(0, maxJumps - 1);
    }

    public string CurrentMessage
    {
        get { return Time.time < messageUntil ? message : ""; }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isDashing = false;
        Sons.Tocar(Sons.MORTE);
        Sons.Loop(this, Sons.SKATE_LOOP, false); // desativa os sons de movimento

        // para todo o movimento
        deathPosition = transform.position;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        originalBodyType = rb.bodyType;
        rb.bodyType = RigidbodyType2D.Kinematic;

        animator.speed = deathAnimationSpeed;
        if (hasSpeedParam) animator.SetFloat(speedParam, 0f);
        if (hasDeathTrigger) animator.SetTrigger(deathTrigger);

        StartCoroutine(RespawnAfterDelay());
    }

    void LateUpdate()
    {
        if (isDead)
            transform.position = deathPosition;
    }

    IEnumerator RespawnAfterDelay() // vnasce depois do Delay
    {
        yield return new WaitForSeconds(respawnDelay);
        Respawn();
    }

    void Respawn()
    {
        // player nasce no inicio se não tiver checkpoint ou nasce no ultimo checkpoint
        transform.position = Checkpoint.existeCheckpointAtivo ? Checkpoint.ultimaPosicaoRespawn : startPosition;

        // Ativa a fisica
        rb.bodyType = originalBodyType;
        rb.linearVelocity = Vector2.zero;

        // Dá reset ao Animator
        animator.speed = 1f;
        animator.Rebind();
        animator.Update(0f);

        jumpsRemaining = 0;
        health = maxHealth;
        isDead = false;
    }

    // =========================== Chão e Armadilhas ===========================

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckTrap(collision.gameObject);
        CheckLanding(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckTrap(collision.gameObject);
        CheckLanding(collision);
    }

    // ---------- Armadilhas ----------

    void OnTriggerEnter2D(Collider2D other)
    {
        CheckTrap(other.gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        CheckTrap(other.gameObject);
    }

    void CheckTrap(GameObject obj)
    {
        if (isDead || string.IsNullOrEmpty(trapTag))
            return;

        // Morte Instantanea ao tocar na trap
        if (string.Equals(obj.tag, trapTag, System.StringComparison.OrdinalIgnoreCase))
            Die();
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // sai do chão
        if (collision.gameObject.CompareTag(groundTag))
            SetGrounded(false);
    }

    // Toca no chão
    void CheckLanding(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(groundTag))
            return;

        if (rb.linearVelocity.y > 0.1f)
            return;

        if (!TouchesFromAbove(collision))
            return;

        if (jumpsRemaining != AllowedJumps())
        {
            if (!isDead) Sons.Tocar(Sons.ATERRAR, 0.7f);
            jumpsRemaining = AllowedJumps();
            ClearJumpTriggers();
        }
        SetGrounded(true);
    }


    bool TouchesFromAbove(Collision2D collision) // devolve true se tocar na parte de baixo do colisor do player
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
                return true;
        }
        return false;
    }
}