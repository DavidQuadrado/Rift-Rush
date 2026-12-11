// =====================================================================
//  SCRIPT LaserFollow - Vai para a ultima direção do player
// =====================================================================

using UnityEngine;

public class LaserFollow : MonoBehaviour
{

    [Header("Sprites do laser")]
    [Tooltip("Sprite no momento do disparo")]
    public Sprite spriteShot;
    [Tooltip("Sprite enquanto o laser viaja")]
    public Sprite spriteWay;
    [Tooltip("Sprite do HIT")]
    public Sprite spriteOnHit;

    public const string CAMINHO_ON_HIT = "Assets/Sprites/lasers.png#lasers_5";
    public static string[] TodosCaminhos() { return new[] { CAMINHO_ON_HIT }; }

    [Header("Tamanho de cada estado")]
    public float tamanhoShot = 3f;
    public float tamanhoWay = 3f;
    public float tamanhoOnHit = 3f;

    [Header("Duração dos estados")]
    [Tooltip("Segundos para disparar")]
    public float duracaoShot = 0.1f;
    [Tooltip("Segundos para desaparecer")]
    public float duracaoOnHit = 0.2f;

    [Header("Explosão ao bater no chão")]
    [Tooltip("Ligado = quando bate num Ground mostra o Sprite On Hit direito (sem rodar com o laser)")]
    public bool explodirNoChao = true;
    [Tooltip("Segundos que a explosão fica no ecrã")]
    public float duracaoExplosao = 0.35f;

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
    public float velocidadeLaser = 8f;
    [Tooltip("Distância máxima do laser. O Player tem de estar a esta distância para a máquina disparar.")]
    public float alcance = 15f;

    [Header("Disparo")]
    [Tooltip("Segundos entre cada disparo")]
    public float intervalo = 2f;
    [Tooltip("Segundos até ao primeiro disparo")]
    public float atrasoInicial = 1f;
    [Tooltip("Opcional: objeto vazio de onde sai o laser. Se vazio, sai do centro da máquina.")]
    public Transform pontoDisparo;
    [Tooltip("Ligado = o laser atravessa o Ground onde a máquina está pousada")]
    public bool atravessarChaoDaMaquina = true;

    // =========================== Variáveis ===========================

    private float proximoDisparo;        
    private SpriteRenderer spritelaser;
    private Transform jogador; 

    [HideInInspector] public System.Collections.Generic.List<Collider2D> chaoIgnorado
        = new System.Collections.Generic.List<Collider2D>();

    // =========================== Eventos ===========================

    void Start()
    {
        spritelaser = GetComponent<SpriteRenderer>();
        proximoDisparo = Time.time + atrasoInicial;

        if (spriteOnHit == null)
        {
#if UNITY_EDITOR
            spriteOnHit = TeclasUI.CarregarNoEditor(CAMINHO_ON_HIT);
#else
            SpritesDosCaminhos lista = Resources.Load<SpritesDosCaminhos>(SpritesDosCaminhos.NOME);
            if (lista != null) spriteOnHit = lista.Procurar(CAMINHO_ON_HIT);
#endif
        }

        if (atravessarChaoDaMaquina)
            EncontrarChaoDaMaquina();
    }

    void Update()
    {
        if (Time.time < proximoDisparo)
            return;

        if (!JogadorDentroDoAlcance())
            return;

        if (spriteShot != null || spriteWay != null)
            Disparar();

        proximoDisparo = Time.time + intervalo;
    }

    // =========================== Funções ===========================

    void EncontrarChaoDaMaquina()
    {
        Bounds b;
        if (spritelaser != null) b = spritelaser.bounds;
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


    void Disparar() // criar op laser
    {
        Vector2 dir = DirecaoVetor();   // direção da maquina ao jogador
        Vector3 origem = pontoDisparo != null ? pontoDisparo.position : transform.position;

        GameObject laser = new GameObject("Laser");
        laser.transform.position = origem;
        Sons.TocarEm(Sons.LASER, origem, 0.7f);

        laser.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        SpriteRenderer sr = laser.AddComponent<SpriteRenderer>();
        if (spritelaser != null)
        {
            sr.sortingLayerID = spritelaser.sortingLayerID;
            sr.sortingOrder = spritelaser.sortingOrder + 1;
        }

        BoxCollider2D col = laser.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        Rigidbody2D rb = laser.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;   // não cai


        TiroLaserFollow tiro = laser.AddComponent<TiroLaserFollow>(); // trata movimento e acerto
        tiro.Iniciar(this, dir);
    }

    Vector3 Origem() // origem do laser
    {
        return pontoDisparo != null ? pontoDisparo.position : transform.position;
    }


    Transform Jogador() // procura a posicao do player
    {
        if (jogador == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null) jogador = go.transform;
        }
        return jogador;
    }

    Vector2 CentroJogador(Transform j)
    {
        SpriteRenderer srJogador = j.GetComponent<SpriteRenderer>();
        return srJogador != null ? (Vector2)srJogador.bounds.center : (Vector2)j.position;
    }

    bool JogadorDentroDoAlcance()
    {
        Transform j = Jogador();
        return j != null && Vector2.Distance(Origem(), CentroJogador(j)) <= alcance;
    }

    public Vector2 DirecaoVetor()
    {
        Transform j = Jogador();
        if (j == null) return Vector2.left;

        Vector2 alvo = CentroJogador(j) - (Vector2)Origem();
        return alvo.sqrMagnitude > 0.0001f ? alvo.normalized : Vector2.left;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 origem = pontoDisparo != null ? pontoDisparo.position : transform.position;
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireSphere(origem, alcance);
    }
}

// =====================================================================
//  TiroLaserFollow
// =====================================================================
public class TiroLaserFollow : MonoBehaviour
{
    // =========================== Variáveis ===========================

    private LaserFollow maquina;
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private Rigidbody2D rb;
    private Vector3 origem;
    private float fimShot;
    private bool disparado = false;
    private bool acertou = false;
    private Vector2 posAnterior;
    private readonly System.Collections.Generic.List<Collider2D> groundDaSaida = new System.Collections.Generic.List<Collider2D>();

    // =========================== Funções ===========================

    public void Iniciar(LaserFollow dono, Vector2 dir)
    {
        maquina = dono;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        origem = transform.position;

        foreach (Collider2D c in Physics2D.OverlapPointAll(origem))
            if (c.CompareTag("Ground") && !groundDaSaida.Contains(c)) groundDaSaida.Add(c);
        posAnterior = origem;

        // Estado 1: Disparar
        if (maquina.spriteShot != null)
            MudarSprite(maquina.spriteShot, maquina.tamanhoShot);
        else
            MudarSprite(maquina.spriteWay, maquina.tamanhoWay);
        fimShot = Time.time + maquina.duracaoShot;

        rb.linearVelocity = dir * maquina.velocidadeLaser;
    }

    // =========================== Eventos ===========================

    void Update()
    {
        Sons.LoopEm(this, Sons.LASER_VOO, !acertou && maquina != null, transform.position, Sons.volumeLaserVoo);

        if (acertou || maquina == null) return;

        // Estado 2: Caminho do Laser
        if (!disparado && Time.time >= fimShot)
        {
            disparado = true;
            if (maquina.spriteWay != null)
                MudarSprite(maquina.spriteWay, maquina.tamanhoWay);
        }

        if (Vector3.Distance(origem, transform.position) >= maquina.alcance)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (acertou || maquina == null) return;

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

    void PosicionarNoJogador(Collider2D corpo) // coloca o laser no local de colisao com o jogador
    {
        Vector2 centro = corpo.bounds.center;
        Vector2 borda = corpo.ClosestPoint(transform.position);  // ponto mais perto do laser
        Vector2 ponto = Vector2.Lerp(borda, centro, maquina.entradaNoJogador);
        rb.interpolation = RigidbodyInterpolation2D.None;
        rb.position = ponto;
        transform.position = new Vector3(ponto.x, ponto.y, transform.position.z);
    }

    // Estado 3: Quando Acerta
    void Acertar()
    {
        acertou = true;
        rb.linearVelocity = Vector2.zero;   // para laser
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

    void FixedUpdate()
    {
        if (acertou || maquina == null) return;

        Vector2 atual = rb.position;
        groundDaSaida.RemoveAll(c => c == null || !c.enabled || !c.OverlapPoint(atual));

        Vector2 ponta = atual + PontaRelativa();

        float maisPerto = float.MaxValue;
        Vector2 ponto = ponta;
        foreach (RaycastHit2D h in Physics2D.LinecastAll(posAnterior, ponta))
        {
            Collider2D c = h.collider;
            if (c == null || c.isTrigger || !c.CompareTag("Ground") || groundDaSaida.Contains(c)) continue;
            if (c.transform.IsChildOf(maquina.transform)) continue;
            if (h.distance < maisPerto) { maisPerto = h.distance; ponto = h.point; }
        }
        posAnterior = ponta;

        if (maisPerto < float.MaxValue)
        {
            rb.position = ponto;
            transform.position = new Vector3(ponto.x, ponto.y, transform.position.z);
            if (maquina.explodirNoChao) Explodir();
            else Acertar();
        }
    }

    Vector2 PontaRelativa()
    {
        if (sr == null || sr.sprite == null) return Vector2.zero;
        Bounds b = sr.sprite.bounds;
        Vector3 local = new Vector3(b.center.x + b.extents.x * maquina.comprimentoHitbox, b.center.y, 0f);

        return (Vector2)(transform.TransformPoint(local) - transform.position);
    }

    void Explodir()
    {
        acertou = true;
        rb.linearVelocity = Vector2.zero;
        col.enabled = false;

        if (maquina.spriteOnHit == null) { Destroy(gameObject); return; }
        transform.rotation = Quaternion.identity;
        MudarSprite(maquina.spriteOnHit, maquina.tamanhoOnHit);
        Destroy(gameObject, Mathf.Max(0.01f, maquina.duracaoExplosao));
    }

      // =========================== Funções Estética ===========================

    void MudarSprite(Sprite novo, float tamanho)
    {
        if (novo == null) return;
        sr.sprite = novo;
        transform.localScale = Vector3.one * tamanho;

        if (col.enabled)
        {
            col.size = new Vector2(novo.bounds.size.x * maquina.comprimentoHitbox, novo.bounds.size.y * maquina.espessuraHitbox);
            col.offset = novo.bounds.center;
        }
    }
}