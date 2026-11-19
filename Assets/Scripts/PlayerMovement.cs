using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Aparência")]
    [Tooltip("Sprite do jogador (opcional). Se vazio, usa o que já está no Sprite Renderer.")]
    public Sprite sprite;
    [Tooltip("Animator Controller com as animações (opcional). Se vazio, usa o que já está no Animator.")]
    public RuntimeAnimatorController animacoes;
    [Tooltip("Liga se o sprite estiver desenhado a olhar para a ESQUERDA")]
    public bool spriteOlhaParaEsquerda = false;
    [Tooltip("Tamanho do jogador (0 = não mexe na escala)")]
    public float tamanho = 0f;

    [Header("Nomes dos parâmetros no Animator")]
    [Tooltip("Parâmetro Float com a velocidade (andar / parado)")]
    public string paramVelocidade = "Speed";
    [Tooltip("Trigger da animação de dano")]
    public string triggerDano = "Hurt";
    [Tooltip("Trigger da 2.ª animação de dano (opcional, ex.: quando fica com a última vida)")]
    public string triggerDano2 = "Hurt2";
    [Tooltip("Ligado = usa a 2.ª animação de dano quando fica só com 1 vida. Desligado = alterna entre as duas.")]
    public bool dano2NaUltimaVida = true;
    [Tooltip("Trigger da animação de morte")]
    public string triggerMorte = "Death";
    [Tooltip("Trigger do salto (usado no 1.º salto e no salto duplo)")]
    public string triggerSalto = "Jump";
    [Tooltip("Nome do ESTADO de salto no Animator (para recomeçar a animação no salto duplo)")]
    public string estadoSalto = "Jump";
    [Tooltip("Trigger do dash")]
    public string triggerDash = "Dash";
    [Tooltip("Nome do ESTADO de dash no Animator. O dash começa logo, mesmo a meio de outra animação (ex.: salto).")]
    public string estadoDash = "Dash";
    [Tooltip("Parâmetro Bool (opcional): true quando está no chão")]
    public string paramNoChao = "Grounded";
    [Tooltip("Mostra na Console cada animação de salto que é pedida")]
    public bool debugAnimacoes = false;

    [Header("Controlos")]
    public KeyCode teclaEsquerda = KeyCode.A;
    public KeyCode teclaDireita = KeyCode.D;
    public KeyCode teclaSalto = KeyCode.Space;
    public KeyCode teclaDash = KeyCode.Return;

    [Header("Movimento")]
    public float speed = 5f;
    public float jumpForce = 13f;
    [Tooltip("Quantos saltos pode dar antes de tocar no chão (2 = salto duplo)")]
    public int numeroSaltos = 2;
    [Tooltip("Tag dos objetos que contam como chão")]
    public string tagChao = "Ground";
    [Tooltip("Tag das armadilhas: tocar num objeto com esta tag mata o jogador logo")]
    public string tagArmadilha = "Trap";

    [Header("Habilidades (podem ser dadas por itens Key)")]
    [Tooltip("Desliga para o jogador começar SEM salto duplo e o ganhar com um item")]
    public bool podeSaltoDuplo = true;
    [Tooltip("Desliga para o jogador começar SEM dash e o ganhar com um item")]
    public bool podeDash = true;

    [Header("Dash")]
    public float dashDistance = 3f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 5f;
    [Tooltip("Durante o dash o jogador não leva dano")]
    public bool invencivelNoDash = true;

    [Header("Paredes")]
    [Tooltip("Ligado = o collider do jogador não tem atrito, por isso não fica agarrado às paredes quando andas contra elas")]
    public bool semAtritoNasParedes = true;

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

    [Header("Teclas de teste")]
    [Tooltip("Desliga quando o jogo estiver pronto")]
    public bool teclasDeTeste = true;
    public KeyCode teclaDano = KeyCode.H;
    public KeyCode teclaMorrer = KeyCode.K;
    [Tooltip("Tecla + (normal ou numérico) dá 1 bateria")]
    public bool maisDaBateria = true;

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
    private bool viradoEsquerda = false;

    private bool isDashing = false;
    private float dashTimer = 0f;
    private float dashSpeed;
    private float dashDirection;

    private float nextDashTime = 0f;

    // Para não dar avisos se o Animator não tiver estes parâmetros
    private bool temVelocidade, temDano, temDano2, temMorte, temSalto, temDash, temNoChao;
    private bool ultimoDanoFoi2 = false;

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

        // Sem atrito: ao andar contra uma parede o jogador escorrega e cai, em vez de ficar preso nela.
        // (A velocidade é definida no Update, por isso continua a parar logo quando largas a tecla.)
        if (semAtritoNasParedes)
        {
            PhysicsMaterial2D semAtrito = new PhysicsMaterial2D("SemAtrito") { friction = 0f, bounciness = 0f };
            foreach (Collider2D c in GetComponents<Collider2D>())
                c.sharedMaterial = semAtrito;
        }

        if (rb == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError("Falta um componente no Player! (Rigidbody2D, Animator ou SpriteRenderer)", this);
        }

        // Aplica o que foi escolhido no Inspector
        if (sprite != null && spriteRenderer != null)
            spriteRenderer.sprite = sprite;

        if (animacoes != null && animator != null)
            animator.runtimeAnimatorController = animacoes;

        if (tamanho > 0f)
            transform.localScale = new Vector3(tamanho, tamanho, 1f);

        // Procura cada parâmetro; se o nome do Inspector não existir, tenta nomes parecidos
        temVelocidade = EncontrarParametro(ref paramVelocidade, true, "Speed", "speed", "Velocidade");
        temDano       = EncontrarParametro(ref triggerDano, true, "Hurt", "hurt", "Dano");
        temDano2      = EncontrarParametro(ref triggerDano2, false, "Hurt2", "Hurt_2", "hurt2");
        temMorte      = EncontrarParametro(ref triggerMorte, true, "Death", "death", "Morte");
        temSalto      = EncontrarParametro(ref triggerSalto, true, "Jump", "jump", "Salto");
        temDash       = EncontrarParametro(ref triggerDash, true, "Dash", "dash");
        temNoChao     = EncontrarParametro(ref paramNoChao, false, "Grounded", "IsGrounded", "NoChao");

        AtualizarVirar();

        startPosition = transform.position;
        vida = vidaMaxima;

        // Limpa checkpoints de uma partida anterior
        Checkpoint.existeCheckpointAtivo = false;
    }

    void Update()
    {
        // Adicionar 1 bateria com a tecla + (teclado normal ou numérico)
        if (teclasDeTeste && maisDaBateria && Input.inputString.Contains("+"))
            AdicionarBaterias(1);

        if (isDead || isDashing)
            return;

        float move = 0f;

        if (Input.GetKey(teclaEsquerda))
            move = -1f;

        if (Input.GetKey(teclaDireita))
            move = 1f;

        rb.linearVelocity = new Vector2(
            move * speed,
            rb.linearVelocity.y
        );

        if (temVelocidade)
            animator.SetFloat(paramVelocidade, Mathf.Abs(move));

        if (move < 0)
            viradoEsquerda = true;
        else if (move > 0)
            viradoEsquerda = false;
        AtualizarVirar();

        // Salto (duplo, triplo... conforme 'Numero Saltos')
        if (Input.GetKeyDown(teclaSalto) && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x, 0f
            );

            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            // Os dois saltos usam a animação Jump
            bool primeiroSalto = jumpsRemaining == SaltosPermitidos();
            AnimarSalto();

            if (debugAnimacoes)
                Debug.Log("[Player] " + (primeiroSalto ? "1.º salto" : "Salto duplo")
                          + " | parâmetro '" + triggerSalto + "' existe: " + temSalto, this);

            jumpsRemaining--;
            DefinirNoChao(false);
        }

        if (teclasDeTeste)
        {
            // Receber dano
            if (Input.GetKeyDown(teclaDano))
                TakeDamage();

            // Morrer
            if (Input.GetKeyDown(teclaMorrer))
                Die();
        }

        // Dash
        if (Input.GetKeyDown(teclaDash))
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

    void AtualizarVirar()
    {
        if (spriteRenderer != null)
            spriteRenderer.flipX = viradoEsquerda != spriteOlhaParaEsquerda;
    }

    bool TemParametro(string nome)
    {
        if (animator == null || string.IsNullOrEmpty(nome) || animator.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.name == nome)
                return true;
        }
        return false;
    }

    // Usa o nome do Inspector; se não existir, experimenta os alternativos e corrige o campo
    bool EncontrarParametro(ref string nome, bool obrigatorio, params string[] alternativos)
    {
        if (TemParametro(nome))
            return true;

        foreach (string alt in alternativos)
        {
            if (TemParametro(alt))
            {
                nome = alt;
                return true;
            }
        }

        if (obrigatorio)
            Debug.LogWarning("[Player] O Animator não tem o parâmetro '" + nome + "'. Cria-o no Animator ou corrige o nome no Inspector.", this);
        return false;
    }

    // Limpa triggers que ficaram "pendurados" (ex.: Jump carregado mas não usado)
    void LimparTriggersSalto()
    {
        if (temSalto) animator.ResetTrigger(triggerSalto);
    }

    // Toca a animação de salto. Se já estiver no estado Jump (salto duplo), recomeça-a do início.
    void AnimarSalto()
    {
        if (animator == null) return;

        AnimatorStateInfo atual = animator.GetCurrentAnimatorStateInfo(0);
        if (!string.IsNullOrEmpty(estadoSalto) && atual.IsName(estadoSalto))
        {
            animator.Play(atual.fullPathHash, 0, 0f);
            if (temSalto) animator.ResetTrigger(triggerSalto);
        }
        else if (temSalto)
        {
            animator.SetTrigger(triggerSalto);
        }
    }

    // Sem salto duplo só pode saltar 1 vez
    int SaltosPermitidos()
    {
        return podeSaltoDuplo ? Mathf.Max(1, numeroSaltos) : 1;
    }

    void StartDash()
    {
        if (isDead || isDashing || !podeDash)
            return;

        if (Time.time < nextDashTime)
            return;

        dashDirection = viradoEsquerda ? -1f : 1f;

        dashSpeed = dashDistance / dashDuration;

        dashTimer = dashDuration;
        isDashing = true;

        nextDashTime = Time.time + dashCooldown;

        AnimarDash();
    }

    // O dash tem PRIORIDADE: salta logo para a animação de dash,
    // sem esperar que o salto (ou outra transição) acabe.
    void AnimarDash()
    {
        if (animator == null) return;

        // Cancela pedidos de salto pendentes para não "roubarem" a vez
        LimparTriggersSalto();

        int hashDash = Animator.StringToHash(estadoDash);
        if (!string.IsNullOrEmpty(estadoDash) && animator.HasState(0, hashDash))
        {
            animator.Play(hashDash, 0, 0f);
            if (temDash) animator.ResetTrigger(triggerDash);
        }
        else if (temDash)
        {
            animator.SetTrigger(triggerDash);
        }
    }

    void DefinirNoChao(bool valor)
    {
        if (temNoChao)
            animator.SetBool(paramNoChao, valor);
    }

    public void TakeDamage()
    {
        if (isDead)
            return;

        if (isDashing && invencivelNoDash)
            return;

        vida--;

        if (vida <= 0)
        {
            vida = 0;
            Die();
            return;
        }

        // Escolhe qual animação de dano usar
        bool usar2;
        if (!temDano2) usar2 = false;
        else if (!temDano) usar2 = true;
        else if (dano2NaUltimaVida) usar2 = vida == 1;
        else usar2 = !ultimoDanoFoi2; // alterna
        ultimoDanoFoi2 = usar2;

        if (usar2)
            animator.SetTrigger(triggerDano2);
        else if (temDano)
            animator.SetTrigger(triggerDano);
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

    // Usado por armadilhas e outros scripts
    public bool EstaEmDash { get { return isDashing; } }
    public bool EstaMorto { get { return isDead; } }

    // true enquanto ainda há salto disponível (volta a true ao tocar no chão)
    public bool DoubleJumpDisponivel
    {
        get { return podeSaltoDuplo && jumpsRemaining > 0; }
    }

    // ---------- Habilidades (usado pelos itens Key) ----------

    // Liga o salto duplo e dá logo os saltos extra (mesmo se for apanhado no ar)
    public void DesbloquearSaltoDuplo()
    {
        if (podeSaltoDuplo) return;
        podeSaltoDuplo = true;
        jumpsRemaining += Mathf.Max(0, numeroSaltos - 1);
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
        if (temVelocidade) animator.SetFloat(paramVelocidade, 0f);
        if (temMorte) animator.SetTrigger(triggerMorte);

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

    // ---------- Chão ----------
    // Só conta como "aterrar" quando toca no chão POR CIMA.
    // Bater com a cabeça por baixo de uma plataforma ou encostar-se ao lado NÃO dá saltos de volta.

    void OnCollisionEnter2D(Collision2D collision)
    {
        VerificarArmadilha(collision.gameObject);
        VerificarAterrar(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        VerificarArmadilha(collision.gameObject);
        // Para o caso de ter tocado primeiro de lado e depois ficar em cima
        VerificarAterrar(collision);
    }

    // ---------- Armadilhas ----------
    // Tocar em qualquer objeto com a tag das armadilhas (collider normal ou trigger) = morte instantânea

    void OnTriggerEnter2D(Collider2D other)
    {
        VerificarArmadilha(other.gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        VerificarArmadilha(other.gameObject);
    }

    void VerificarArmadilha(GameObject obj)
    {
        if (isDead || string.IsNullOrEmpty(tagArmadilha))
            return;

        // Aceita "Trap", "trap", "TRAP"...
        if (string.Equals(obj.tag, tagArmadilha, System.StringComparison.OrdinalIgnoreCase))
            Die();
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        // Saiu do chão (saltou ou caiu de uma plataforma)
        if (collision.gameObject.CompareTag(tagChao))
            DefinirNoChao(false);
    }

    void VerificarAterrar(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(tagChao))
            return;

        // Ainda a subir (acabou de saltar) -> não conta
        if (rb.linearVelocity.y > 0.1f)
            return;

        if (!TocaPorCima(collision))
            return;

        if (jumpsRemaining != SaltosPermitidos())
        {
            jumpsRemaining = SaltosPermitidos();
            LimparTriggersSalto();
        }
        DefinirNoChao(true);
    }

    // true se algum ponto de contacto está por baixo dos pés (a normal aponta para cima)
    bool TocaPorCima(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
                return true;
        }
        return false;
    }
}