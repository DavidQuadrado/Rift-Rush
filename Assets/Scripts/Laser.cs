// =====================================================================
//  SCRIPT Laser Normal - numa direção
// =====================================================================

using UnityEngine;

public class Laser : MonoBehaviour
{
    public enum Direcao { Esquerda, Direita, Cima, Baixo }

    // =========================== Controlar Variáveis dentro do Engine ===========================

    [Header("Sprites do laser ")]
    [Tooltip("Sprite no momento do disparo")]
    public Sprite spriteShot;
    [Tooltip("Sprite enquanto o laser viaja")]
    public Sprite spriteWay;
    [Tooltip("Sprite quando o laser bate em algo")]
    public Sprite spriteOnHit;

    [Header("Tamanho de cada estado")]
    public float tamanhoShot = 3f;
    public float tamanhoWay = 3f;
    public float tamanhoOnHit = 3f;

    [Header("Duração dos estados")]
    [Tooltip("Segundos que o sprite Shot fica antes de passar a Way")]
    public float duracaoShot = 0.1f;
    [Tooltip("Segundos até desaparecer")]
    public float duracaoOnHit = 0.2f;

    [Header("Explosão no jogador")]
    [Tooltip("Onde aparece a explosão quando o laser acerta no jogador.\n0 = na borda do corpo do jogador (onde o laser tocou)\n1 = no centro do jogador")]
    [Range(0f, 1f)] public float entradaNoJogador = 0.3f;

    [Header("Hitbox do laser")]
    [Tooltip("Altura da hitbox, em relação à altura da imagem do laser (1 = imagem toda). " +
             "O feixe ocupa só ~15-20% da imagem, por isso 0.2 fica justo ao desenho.")]
    [Range(0.02f, 1f)] public float espessuraHitbox = 0.2f;
    [Tooltip("Comprimento da hitbox, em relação ao comprimento da imagem do laser (1 = imagem toda)")]
    [Range(0.05f, 1f)] public float comprimentoHitbox = 0.9f;

    [Header("Laser")]
    [Tooltip("Para onde a máquina está virada")]
    public Direcao direcao = Direcao.Baixo;
    [Tooltip("Largura da zona à frente da máquina.")]
    public float larguraDetecao = 1.5f;
    public float velocidadeLaser = 8f;
    [Tooltip("Distância máxima que o laser percorre antes de desaparecer")]
    public float alcance = 15f;

    [Header("Disparo")]
    [Tooltip("Segundos entre cada disparo")]
    public float intervalo = 2f;
    [Tooltip("Segundos até ao primeiro disparo")]
    public float atrasoInicial = 1f;
    [Header("Ponto de saída do laser")]
    [Tooltip("Onde o laser nasce, em relação ao centro da máquina (X = lados, Y = cima/baixo). " +
             "Aparece como um círculo amarelo na janela Scene.")]
    public Vector2 pontoSaida = Vector2.zero;
    [Tooltip("Opcional: em vez do ponto acima, usa a posição deste objeto (ex.: um objeto vazio filho da máquina)")]
    public Transform pontoDisparo;
    [Tooltip("Ligado = o meio do desenho do laser fica exatamente no ponto de saída (ignora o pivot do sprite)")]
    public bool centrarSprite = true;
    [Tooltip("Empurra só o DESENHO do laser (X = lados, Y = cima/baixo), para acertar com o ponto amarelo " +
             "quando a imagem do laser tem espaço vazio à volta.")]
    public Vector2 ajusteDesenho = Vector2.zero;
    [Tooltip("Segundos iniciais em que o laser anda SEM física (não bate em nada). 0 = física desde o início.")]
    public float tempoSemFisica = 0.1f;
    [Tooltip("Ligado = o laser atravessa o Ground onde a máquina está pousada")]
    public bool atravessarChaoDaMaquina = true;

    [Header("Layers do laser")]
    [Tooltip("Layer de física do laser (nome como aparece em Layer, no topo do Inspector). Vazio = Default.")]
    public string layerFisica = "";
    [Tooltip("Sorting Layer do desenho do laser (nome como aparece no Sprite Renderer). Vazio = igual à máquina.")]
    public string sortingLayer = "";
    [Tooltip("Order in Layer do laser (maior = mais à frente)")]
    public int ordemDesenho = 10;

    [Header("Animação da máquina (Animator)")]
    [Tooltip("Trigger do Animator que toca a animação de disparo")]
    public string triggerDisparo = "Shot";
    [Tooltip("Segundos entre começar a animação e o laser sair (para bater certo com o frame do tiro)")]
    public float atrasoLaser = 0f;

    // =========================== Variáveis ===========================

    private float proximoDisparo;
    private SpriteRenderer meuSprite;
    private Transform jogador;
    private Animator animator;
    private bool temTriggerDisparo;


    [HideInInspector] public System.Collections.Generic.List<Collider2D> chaoIgnorado
        = new System.Collections.Generic.List<Collider2D>();

    // =========================== Eventos ===========================

    void Start()
    {
        meuSprite = GetComponent<SpriteRenderer>();
        proximoDisparo = Time.time + atrasoInicial;

        if (atravessarChaoDaMaquina)
            EncontrarChaoDaMaquina();

        animator = GetComponent<Animator>();
        if (animator != null && animator.runtimeAnimatorController != null && !string.IsNullOrEmpty(triggerDisparo))
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == triggerDisparo) temTriggerDisparo = true;
        }
    }

    void EncontrarChaoDaMaquina()
    {
        Bounds b;
        if (meuSprite != null) b = meuSprite.bounds;
        else b = new Bounds(transform.position, Vector3.one * 0.5f);
        b.Expand(new Vector3(0.2f, 0.2f, 100f)); 

        foreach (GameObject g in GameObject.FindGameObjectsWithTag("Ground"))
        {
            foreach (Collider2D c in g.GetComponents<Collider2D>())
            {
                if (b.Intersects(c.bounds))
                    chaoIgnorado.Add(c);
            }
        }
    }

    void Update()
    {
        if (Time.time < proximoDisparo)
            return;

        if (!JogadorNaLinha())
            return;

        if (spriteShot != null || spriteWay != null)
        {
            if (temTriggerDisparo)
                animator.SetTrigger(triggerDisparo);

            if (atrasoLaser > 0f)
                StartCoroutine(DispararDepois(atrasoLaser));
            else
                Disparar();
        }
        
        proximoDisparo = Time.time + intervalo;
    }

    // =========================== Funções ===========================

   
    System.Collections.IEnumerator DispararDepois(float segundos) // espera para disparar
    {
        yield return new WaitForSeconds(segundos);
        Disparar();
    }

    void Disparar()
    {
        Vector2 dir = DirecaoVetor();
        Vector3 origem = Origem();

        GameObject laser = new GameObject("Laser");
        laser.transform.position = origem;
        Sons.TocarEm(Sons.LASER, origem, 0.7f);  

        laser.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        GameObject visual = new GameObject("Visual"); // criar o lase obj filho
        visual.transform.SetParent(laser.transform, false);

        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();

        if (!string.IsNullOrEmpty(sortingLayer))
            sr.sortingLayerName = sortingLayer;
        else if (meuSprite != null)
            sr.sortingLayerID = meuSprite.sortingLayerID;
        sr.sortingOrder = ordemDesenho;

        if (!string.IsNullOrEmpty(layerFisica))
        {
            int layer = LayerMask.NameToLayer(layerFisica);
            if (layer >= 0)
            {
                laser.layer = layer;
                visual.layer = layer;
            }
        }

        BoxCollider2D col = laser.AddComponent<BoxCollider2D>(); // deteta onde toca
        col.isTrigger = true;

        Rigidbody2D rb = laser.AddComponent<Rigidbody2D>(); // colocar fisica
        rb.gravityScale = 0f;   // não cai
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; // movimento suave

        TiroLaser tiro = laser.AddComponent<TiroLaser>(); // trata do movimento e acerto
        tiro.Iniciar(this, dir);
    }

    Vector3 Origem() // Ponto origem do laser 
    {
        if (pontoDisparo != null)
            return pontoDisparo.position;

        return transform.position + new Vector3(pontoSaida.x, pontoSaida.y, 0f);
    }

    Transform Jogador()
    {
        if (jogador == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) jogador = go.transform;
        }
        return jogador;
    }

    Bounds ZonaDetecao() // faz uma box de deteção
    {
        Vector3 dir = DirecaoVetor();
        Vector3 centro = Origem() + dir * (alcance * 0.5f);     // caminho do laser
        bool horizontal = Mathf.Abs(dir.x) > 0.5f;              // esquerda/direita ou cima/baixo
        Vector3 tamanho = horizontal
            ? new Vector3(alcance, larguraDetecao, 1000f)
            : new Vector3(larguraDetecao, alcance, 1000f);
        return new Bounds(centro, tamanho);
    }

    bool JogadorNaLinha()
    {
        Transform j = Jogador();
        if (j == null) return false;

        // deteta o player
        Bounds corpo;
        Collider2D colJogador = j.GetComponent<Collider2D>();
        SpriteRenderer srJogador = j.GetComponent<SpriteRenderer>();
        if (srJogador != null) corpo = srJogador.bounds;
        else if (colJogador != null) corpo = colJogador.bounds;
        else corpo = new Bounds(j.position, Vector3.one * 0.5f);

        return ZonaDetecao().Intersects(corpo);
    }

    public Vector2 DirecaoVetor()
    {
        switch (direcao)
        {
            case Direcao.Direita: return Vector2.right;
            case Direcao.Cima: return Vector2.up;
            case Direcao.Baixo: return Vector2.down;
            default: return Vector2.left;
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 origem = Origem();
        Gizmos.color = Color.red;
        Vector3 dir = DirecaoVetor();
        Gizmos.DrawLine(origem, origem + dir * alcance); // Alcançe max 

        // Ponto de saída do laser
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origem, 0.15f);
        Gizmos.DrawLine(origem + Vector3.left * 0.25f, origem + Vector3.right * 0.25f);
        Gizmos.DrawLine(origem + Vector3.down * 0.25f, origem + Vector3.up * 0.25f);

        Bounds zona = ZonaDetecao();
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireCube(zona.center, new Vector3(zona.size.x, zona.size.y, 0f));
    }
}

// =====================================================================
//  TiroLaser 
// =====================================================================
public class TiroLaser : MonoBehaviour
{
    // =========================== Variáveis ===========================

    private Laser maquina;
    private SpriteRenderer sr; 
    private BoxCollider2D col;
    private Rigidbody2D rb;

    private Vector3 origem;
    private Vector2 velocidade; //  direção + velocidade
    private float fimShot;
    private float fimSemFisica;
    private bool disparado = false;
    private bool acertou = false;
    private bool fisicaLigada = false;
    private Vector2 pontaAnterior;
    private bool temPontaAnterior = false;

    // =========================== Funções ===========================

    public void Iniciar(Laser dono, Vector2 dir)
    {
        maquina = dono;
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        origem = transform.position;
        velocidade = dir * maquina.velocidadeLaser;

        if (maquina.spriteShot != null)
            MudarSprite(maquina.spriteShot, maquina.tamanhoShot);
        else
            MudarSprite(maquina.spriteWay, maquina.tamanhoWay);
        fimShot = Time.time + maquina.duracaoShot;

        if (maquina.tempoSemFisica > 0f)
        {
            rb.simulated = false;
            fimSemFisica = Time.time + maquina.tempoSemFisica;
        }
        else
        {
            LigarFisica();
        }
    }

    void LigarFisica()
    {
        fisicaLigada = true;
        rb.simulated = true;
        rb.position = transform.position;   // continua de onde estava
        rb.linearVelocity = velocidade;
    }

    // =========================== Eventos ===========================

    void Update()
    {
        Sons.LoopEm(this, Sons.LASER_VOO, !acertou && maquina != null, transform.position, Sons.volumeLaserVoo);

        if (acertou || maquina == null) return;

        if (!fisicaLigada)
        {
            transform.position += (Vector3)(velocidade * Time.deltaTime);
            if (Time.time >= fimSemFisica)
                LigarFisica();
        }

        //Estado 1: Disparar Laser
        if (!disparado && Time.time >= fimShot)
        {
            disparado = true;
            if (maquina.spriteWay != null)
                MudarSprite(maquina.spriteWay, maquina.tamanhoWay);
        }

        // desaparece se nao em acertou
        if (Vector3.Distance(origem, transform.position) >= maquina.alcance)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (acertou || maquina == null) return;

        // Ignora a colisao com a máquina
        if (other.transform.IsChildOf(maquina.transform))
            return;

        if (other.CompareTag("Player"))
        {
            PlayerMovement jogador = other.GetComponent<PlayerMovement>();
            if (jogador != null)
                jogador.TakeDamage(); 

            PosicionarNoJogador(other);   // explosão em cima do jogador
            Acertar();
        }
        else if (other.CompareTag("Ground"))
        {
            return;
        }
    }

    void FixedUpdate()
    {
        if (acertou || maquina == null || !fisicaLigada) return;

        Vector2 ponta = Ponta();   // local da ponta do laser
        if (!temPontaAnterior)
        {
            pontaAnterior = transform.position;
            temPontaAnterior = true;
        }

        float maisPerto = float.MaxValue;
        Vector2 ponto = ponta;
        foreach (RaycastHit2D h in Physics2D.LinecastAll(pontaAnterior, ponta))
        {
            Collider2D c = h.collider;
            if (c == null || c.isTrigger || !c.CompareTag("Ground")) continue;
            if (c.transform.IsChildOf(maquina.transform)) continue;
            if (maquina.chaoIgnorado.Contains(c)) continue;
            if (c.OverlapPoint(origem)) continue;
            if (h.distance < maisPerto) { maisPerto = h.distance; ponto = h.point; }
        }
        pontaAnterior = ponta;

        if (maisPerto < float.MaxValue)
        {
            rb.position = ponto;
            transform.position = new Vector3(ponto.x, ponto.y, transform.position.z);
            Acertar();
        }
    }

    Vector2 Ponta()
    {
        if (sr == null || sr.sprite == null) return transform.position;
        Bounds b = sr.sprite.bounds; // coordenadas da ponta
        Vector3 localDesenho = new Vector3(b.center.x + b.extents.x * maquina.comprimentoHitbox, b.center.y, 0f);
        return sr.transform.TransformPoint(localDesenho);
    }

    // =========================== Funções ===========================

  
    void PosicionarNoJogador(Collider2D corpo) // coloca o laser no local de colisao com o jogador
    {
        Vector2 centro = corpo.bounds.center;
        Vector2 borda = corpo.ClosestPoint(transform.position);  // ponto mais perto do laser
        Vector2 ponto = Vector2.Lerp(borda, centro, maquina.entradaNoJogador);
        rb.interpolation = RigidbodyInterpolation2D.None;
        rb.position = ponto;
        transform.position = new Vector3(ponto.x, ponto.y, transform.position.z);
    }


    // Estado 3: ON HIT
    void Acertar()
    {
        acertou = true;
        rb.linearVelocity = Vector2.zero;   // para o laser
        col.enabled = false;

        if (maquina.spriteOnHit != null)
        {
            MudarSprite(maquina.spriteOnHit, maquina.tamanhoOnHit);
            Destroy(gameObject, maquina.duracaoOnHit);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // =========================== Funções Estética ===========================

    void MudarSprite(Sprite novo, float tamanho)
    {
        if (novo == null) return;
        sr.sprite = novo;
        transform.localScale = Vector3.one * tamanho;

        bool centrar = maquina != null && maquina.centrarSprite;
        Vector3 local = centrar ? -novo.bounds.center : Vector3.zero;

        if (maquina != null && maquina.ajusteDesenho != Vector2.zero)
            local += transform.InverseTransformVector(maquina.ajusteDesenho);

        sr.transform.localPosition = local;

        if (col.enabled)
        {
            col.size = new Vector2(novo.bounds.size.x * maquina.comprimentoHitbox, novo.bounds.size.y * maquina.espessuraHitbox);
            col.offset = centrar ? Vector2.zero : (Vector2)novo.bounds.center;
        }
    }
}