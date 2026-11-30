using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{
    [Header("Aparência")]
    [Tooltip("Sprite do jogador (opcional). Se vazio, usa o que já está no Sprite Renderer.")]
    public Sprite sprite;
    [FormerlySerializedAs("animacoes")]
    [Tooltip("Animator Controller com as animações (opcional). Se vazio, usa o que já está no Animator.")]
    public RuntimeAnimatorController animations;
    [FormerlySerializedAs("spriteOlhaParaEsquerda")]
    [Tooltip("Liga se o sprite estiver desenhado a olhar para a ESQUERDA")]
    public bool spriteFacesLeft = false;
    [FormerlySerializedAs("tamanho")]
    [Tooltip("Tamanho do jogador (0 = não mexe na escala)")]
    public float size = 0f;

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
    [FormerlySerializedAs("debugAnimacoes")]
    [Tooltip("Mostra na Console cada animação de salto que é pedida")]
    public bool debugAnimations = false;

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

    [FormerlySerializedAs("semAtritoNasParedes")]
    [Header("Paredes")]
    [Tooltip("Ligado = o collider do jogador não tem atrito, por isso não fica agarrado às paredes quando andas contra elas")]
    public bool noWallFriction = true;

    [Header("Morte / Respawn")]
    [Tooltip("Tempo (segundos) entre morrer e renascer")]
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

    [FormerlySerializedAs("teclasDeTeste")]
    [Header("Teclas de teste")]
    [Tooltip("Desliga quando o jogo estiver pronto")]
    public bool debugKeys = true;
    [FormerlySerializedAs("teclaTesteDano")]
    public UnityEngine.InputSystem.Key debugDamageKey = UnityEngine.InputSystem.Key.H;
    [FormerlySerializedAs("teclaTesteMorrer")]
    public UnityEngine.InputSystem.Key debugDieKey = UnityEngine.InputSystem.Key.K;
    [FormerlySerializedAs("maisDaBateria")]
    [Tooltip("Tecla + (normal ou numérico) dá 1 bateria")]
    public bool plusGivesBattery = true;

    [FormerlySerializedAs("mostrarTextoSimples")]
    [Header("Texto no ecrã")]
    [Tooltip("Texto simples de teste. Desliga quando usares o HUD com Canvas.")]
    public bool showSimpleText = false;
    [FormerlySerializedAs("tamanhoTexto")]
    public int textSize = 32;
    [FormerlySerializedAs("corTexto")]
    public Color textColor = Color.white;

    private string message = "";
    private float messageUntil = 0f;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction dashAction;
    private bool batteryRequested = false;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private int jumpsRemaining = 0;
    private bool isDead = false;
    private bool facingLeft = false;

    private bool isDashing = false;
    private bool somNoChao = false;   // para o som das rodas do skate
    private float dashTimer = 0f;
    private float dashSpeed;
    private float dashDirection;

    private float nextDashTime = 0f;

    // Para não dar avisos se o Animator não tiver estes parâmetros
    private bool hasSpeedParam, hasHurtTrigger, hasHurtTrigger2, hasDeathTrigger, hasJumpTrigger, hasDashTrigger, hasGroundedParam;
    private bool lastHurtWas2 = false;

    // Posição inicial (usada se ainda não houver checkpoint ativo)
    private Vector3 startPosition;

    // Posição onde morreu (o boneco fica preso aqui durante a animação)
    private Vector3 deathPosition;
    private RigidbodyType2D originalBodyType;

    // ---------- Input System ----------

    void OnEnable()
    {
        moveAction = GetAction(moveActionRef, Controls.MOVE);
        jumpAction = GetAction(jumpActionRef, Controls.JUMP);
        dashAction = GetAction(dashActionRef, Controls.DASH);

        moveAction?.Enable();
        jumpAction?.Enable();
        dashAction?.Enable();

        // Tecla + (qualquer teclado / layout) para a bateria de teste
        if (Keyboard.current != null)
            Keyboard.current.onTextInput += OnTextInput;
    }

    void OnDisable()
    {
        if (Keyboard.current != null)
            Keyboard.current.onTextInput -= OnTextInput;
    }

    void OnTextInput(char c)
    {
        if (c == '+')
            batteryRequested = true;
    }

    InputAction GetAction(InputActionReference reference, string targetName)
    {
        if (reference != null && reference.action != null)
            return reference.action;

        InputAction action = InputSystem.actions != null
            ? InputSystem.actions.FindAction(targetName, false)
            : null;

        if (action == null)
            Debug.LogWarning("[Player] Não encontrei a ação '" + targetName + "'. Liga-a no Inspector ou verifica as Project-wide Actions (Project Settings > Input System Package).", this);
        return action;
    }

    // Nome da tecla de dash no teclado (ex.: "Enter"), usado nas mensagens (ex.: Key.cs)
    public string DashKeyName
    {
        get
        {
            InputAction action = dashAction ?? GetAction(dashActionRef, Controls.DASH);
            if (action == null)
                return "?";

            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (action.bindings[i].effectivePath.StartsWith("<Keyboard>"))
                    return action.GetBindingDisplayString(i);
            }
            return action.GetBindingDisplayString();
        }
    }

    bool WasKeyPressed(UnityEngine.InputSystem.Key key)
    {
        return Keyboard.current != null && key != UnityEngine.InputSystem.Key.None && Keyboard.current[key].wasPressedThisFrame;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Sem atrito: ao andar contra uma parede o jogador escorrega e cai, em vez de ficar preso nela.
        // (A velocidade é definida no Update, por isso continua a parar logo quando largas a tecla.)
        if (noWallFriction)
        {
            PhysicsMaterial2D noFriction = new PhysicsMaterial2D("SemAtrito") { friction = 0f, bounciness = 0f };
            foreach (Collider2D c in GetComponents<Collider2D>())
                c.sharedMaterial = noFriction;
        }

        if (rb == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError("Falta um componente no Player! (Rigidbody2D, Animator ou SpriteRenderer)", this);
        }

        // Aplica o que foi escolhido no Inspector
        if (sprite != null && spriteRenderer != null)
            spriteRenderer.sprite = sprite;

        if (animations != null && animator != null)
            animator.runtimeAnimatorController = animations;

        if (size > 0f)
            transform.localScale = new Vector3(size, size, 1f);

        // Procura cada parâmetro; se o nome do Inspector não existir, tenta nomes parecidos
        hasSpeedParam    = FindParameter(ref speedParam, true, "Speed", "speed", "Velocidade");
        hasHurtTrigger   = FindParameter(ref hurtTrigger, true, "Hurt", "hurt", "Dano");
        hasHurtTrigger2  = FindParameter(ref hurtTrigger2, false, "Hurt2", "Hurt_2", "hurt2");
        hasDeathTrigger  = FindParameter(ref deathTrigger, true, "Death", "death", "Morte");
        hasJumpTrigger   = FindParameter(ref jumpTrigger, true, "Jump", "jump", "Salto");
        hasDashTrigger   = FindParameter(ref dashTrigger, true, "Dash", "dash");
        hasGroundedParam = FindParameter(ref groundedParam, false, "Grounded", "IsGrounded", "NoChao");

        UpdateFacing();

        startPosition = transform.position;
        health = maxHealth;

        // Limpa checkpoints de uma partida anterior
        Checkpoint.existeCheckpointAtivo = false;
    }

    void Update()
    {
        // Adicionar 1 bateria com a tecla + (teclado normal ou numérico)
        if (batteryRequested)
        {
            batteryRequested = false;
            if (debugKeys && plusGivesBattery)
                AddBatteries(1);
        }

        // Som das rodas do skate: só no chão e a andar
        Sons.Loop(this, Sons.SKATE_LOOP,
                  !isDead && !isDashing && somNoChao && Mathf.Abs(rb.linearVelocity.x) > 0.5f, Sons.volumeSkate);

        if (isDead || isDashing)
            return;

        float move = 0f;

        if (moveAction != null)
        {
            move = Mathf.Clamp(moveAction.ReadValue<Vector2>().x, -1f, 1f);
            if (Mathf.Abs(move) < deadZone)
                move = 0f;
        }

        rb.linearVelocity = new Vector2(
            move * speed,
            rb.linearVelocity.y
        );

        if (hasSpeedParam)
            animator.SetFloat(speedParam, Mathf.Abs(move));

        if (move < 0)
            facingLeft = true;
        else if (move > 0)
            facingLeft = false;
        UpdateFacing();

        // Salto (duplo, triplo... conforme 'Numero Saltos')
        if (jumpAction != null && jumpAction.WasPressedThisFrame() && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x, 0f
            );

            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            // Os dois saltos usam a animação Jump
            bool firstJump = jumpsRemaining == AllowedJumps();
            AnimateJump();
            Sons.Tocar(firstJump ? Sons.SALTO : Sons.SALTO_DUPLO);

            if (debugAnimations)
                Debug.Log("[Player] " + (firstJump ? "1.º salto" : "Salto duplo")
                          + " | parâmetro '" + jumpTrigger + "' existe: " + hasJumpTrigger, this);

            jumpsRemaining--;
            SetGrounded(false);
        }

        if (debugKeys)
        {
            // Receber dano
            if (WasKeyPressed(debugDamageKey))
                TakeDamage();

            // Morrer
            if (WasKeyPressed(debugDieKey))
                Die();
        }

        // Dash
        if (dashAction != null && dashAction.WasPressedThisFrame())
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

    void UpdateFacing()
    {
        if (spriteRenderer != null)
            spriteRenderer.flipX = facingLeft != spriteFacesLeft;
    }

    bool HasParameter(string targetName)
    {
        if (animator == null || string.IsNullOrEmpty(targetName) || animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.name == targetName)
                return true;
        }
        return false;
    }

    // Usa o nome do Inspector; se não existir, experimenta os alternativos e corrige o campo
    bool FindParameter(ref string targetName, bool required, params string[] alternatives)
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

        if (required)
            Debug.LogWarning("[Player] O Animator não tem o parâmetro '" + targetName + "'. Cria-o no Animator ou corrige o nome no Inspector.", this);
        return false;
    }

    // Limpa triggers que ficaram "pendurados" (ex.: Jump carregado mas não usado)
    void ClearJumpTriggers()
    {
        if (hasJumpTrigger) animator.ResetTrigger(jumpTrigger);
    }

    // Toca a animação de salto. Se já estiver no estado Jump (salto duplo), recomeça-a do início.
    void AnimateJump()
    {
        if (animator == null) return;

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

    // Sem salto duplo só pode saltar 1 vez
    int AllowedJumps()
    {
        return canDoubleJump ? Mathf.Max(1, maxJumps) : 1;
    }

    void StartDash()
    {
        if (isDead || isDashing || !canDash)
            return;

        if (Time.time < nextDashTime)
            return;

        dashDirection = facingLeft ? -1f : 1f;

        dashSpeed = dashDistance / dashDuration;

        dashTimer = dashDuration;
        isDashing = true;

        nextDashTime = Time.time + dashCooldown;

        AnimateDash();
        Sons.Tocar(Sons.DASH);
    }

    // O dash tem PRIORIDADE: salta logo para a animação de dash,
    // sem esperar que o salto (ou outra transição) acabe.
    void AnimateDash()
    {
        if (animator == null) return;

        // Cancela pedidos de salto pendentes para não "roubarem" a vez
        ClearJumpTriggers();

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

    void SetGrounded(bool value)
    {
        somNoChao = value;
        if (hasGroundedParam)
            animator.SetBool(groundedParam, value);
    }

    public void TakeDamage()
    {
        if (isDead)
            return;

        if (isDashing && invincibleWhileDashing)
            return;

        health--;

        if (health <= 0)
        {
            health = 0;
            Die();
            return;
        }

        Sons.Tocar(Sons.DANO);

        // Escolhe qual animação de dano usar
        bool useHurt2;
        if (!hasHurtTrigger2) useHurt2 = false;
        else if (!hasHurtTrigger) useHurt2 = true;
        else if (useHurt2OnLastLife) useHurt2 = health == 1;
        else useHurt2 = !lastHurtWas2; // alterna
        lastHurtWas2 = useHurt2;

        if (useHurt2)
            animator.SetTrigger(hurtTrigger2);
        else if (hasHurtTrigger)
            animator.SetTrigger(hurtTrigger);
    }

    // ---------- Baterias ----------

    public void AddBatteries(int amount)
    {
        batteries += amount;
    }

    // Tenta gastar baterias. Devolve true se tinha que chegue.
    public bool SpendBatteries(int amount)
    {
        if (batteries < amount)
            return false;

        batteries -= amount;
        return true;
    }

    // ---------- Texto no ecrã ----------

    public void ShowMessage(string text, float seconds = 2f)
    {
        message = text;
        messageUntil = Time.time + seconds;
    }

    // ---------- Informação para o HUD ----------

    // 0 = dash pronto, 1 = acabou de ser usado
    public float DashCooldownFraction
    {
        get { return dashCooldown <= 0f ? 0f : Mathf.Clamp01((nextDashTime - Time.time) / dashCooldown); }
    }

    public float DashSecondsRemaining
    {
        get { return Mathf.Max(0f, nextDashTime - Time.time); }
    }

    // Usado por armadilhas e outros scripts
    public bool IsDashing { get { return isDashing; } }
    public bool IsDead { get { return isDead; } }

    // true enquanto ainda há salto disponível (volta a true ao tocar no chão)
    public bool DoubleJumpAvailable
    {
        get { return canDoubleJump && jumpsRemaining > 0; }
    }

    // ---------- Habilidades (usado pelos itens Key) ----------

    // Liga o salto duplo e dá logo os saltos extra (mesmo se for apanhado no ar)
    public void UnlockDoubleJump()
    {
        if (canDoubleJump) return;
        canDoubleJump = true;
        jumpsRemaining += Mathf.Max(0, maxJumps - 1);
    }

    // Usado pelo HUD: devolve a mensagem atual, ou "" se já expirou
    public string CurrentMessage
    {
        get { return Time.time < messageUntil ? message : ""; }
    }

    void OnGUI()
    {
        if (!showSimpleText)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = textSize;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = textColor;

        GUIStyle shadow = new GUIStyle(style);
        shadow.normal.textColor = Color.black;

        string hud = "Vida: " + health + " / " + maxHealth + "\nBaterias: " + batteries;
        Rect r = new Rect(20, 20, 600, textSize * 3);
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), hud, shadow);
        GUI.Label(r, hud, style);

        if (Time.time < messageUntil)
        {
            GUIStyle center = new GUIStyle(style);
            center.alignment = TextAnchor.MiddleCenter;
            center.normal.textColor = Color.yellow;
            GUIStyle centerShadow = new GUIStyle(center);
            centerShadow.normal.textColor = Color.black;

            Rect m = new Rect(0, Screen.height * 0.2f, Screen.width, textSize * 2);
            GUI.Label(new Rect(m.x + 2, m.y + 2, m.width, m.height), message, centerShadow);
            GUI.Label(m, message, center);
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isDashing = false;
        Sons.Tocar(Sons.MORTE);
        Sons.Loop(this, Sons.SKATE_LOOP, false);

        // Congela o boneco onde morreu (não sobe, não cai, não é empurrado)
        deathPosition = transform.position;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        originalBodyType = rb.bodyType;
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Animação de morte mais rápida
        animator.speed = deathAnimationSpeed;
        if (hasSpeedParam) animator.SetFloat(speedParam, 0f);
        if (hasDeathTrigger) animator.SetTrigger(deathTrigger);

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
        health = maxHealth;
        isDead = false;
    }

    // ---------- Chão ----------
    // Só conta como "aterrar" quando toca no chão POR CIMA.
    // Bater com a cabeça por baixo de uma plataforma ou encostar-se ao lado NÃO dá saltos de volta.

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckTrap(collision.gameObject);
        CheckLanding(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CheckTrap(collision.gameObject);
        // Para o caso de ter tocado primeiro de lado e depois ficar em cima
        CheckLanding(collision);
    }

    // ---------- Armadilhas ----------
    // Tocar em qualquer objeto com a tag das armadilhas (collider normal ou trigger) = morte instantânea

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

        // Aceita "Trap", "trap", "TRAP"...
        if (string.Equals(obj.tag, trapTag, System.StringComparison.OrdinalIgnoreCase))
            Die();
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // Saiu do chão (saltou ou caiu de uma plataforma)
        if (collision.gameObject.CompareTag(groundTag))
            SetGrounded(false);
    }

    void CheckLanding(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(groundTag))
            return;

        // Ainda a subir (acabou de saltar) -> não conta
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

    // true se algum ponto de contacto está por baixo dos pés (a normal aponta para cima)
    bool TouchesFromAbove(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
                return true;
        }
        return false;
    }
}