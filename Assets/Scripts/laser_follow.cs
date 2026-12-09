using UnityEngine;

// Põe este script na MÁQUINA que dispara lasers APONTADOS AO JOGADOR.
// Quando o Player está dentro do alcance, de X em X segundos dispara na direção dele.
// Cada laser tem 3 estados:
//   Shot  -> sprite logo a seguir ao disparo
//   Way   -> sprite enquanto viaja
//   OnHit -> sprite quando bate no Player ou no Ground
// Se o laser tocar no Player, o Player perde 1 vida.
public class LaserFollow : MonoBehaviour
{
    [Header("Sprites do laser (desenhados a apontar para a DIREITA)")]
    [Tooltip("Sprite no momento do disparo")]
    public Sprite spriteShot;
    [Tooltip("Sprite enquanto o laser viaja")]
    public Sprite spriteWay;
    [Tooltip("Sprite quando o laser bate em algo. Se ficar vazio, usa o lasers_5 (Sprites/lasers.png).")]
    public Sprite spriteOnHit;

    // Sprite usada quando o 'Sprite On Hit' está vazio
    public const string CAMINHO_ON_HIT = "Assets/Sprites/lasers.png#lasers_5";
    // Usado por Assets/Editor/IncluirBotoesNaBuild.cs para esta sprite ir para a build
    public static string[] TodosCaminhos() { return new[] { CAMINHO_ON_HIT }; }

    [Header("Tamanho de cada estado")]
    public float tamanhoShot = 3f;
    public float tamanhoWay = 3f;
    public float tamanhoOnHit = 3f;

    [Header("Duração dos estados")]
    [Tooltip("Segundos que o sprite Shot fica antes de passar a Way")]
    public float duracaoShot = 0.1f;
    [Tooltip("Segundos que o sprite OnHit fica antes de o laser desaparecer")]
    public float duracaoOnHit = 0.2f;

    [Header("Explosão ao bater no chão (Sprite On Hit = lasers_5)")]
    [Tooltip("Ligado = quando bate num Ground mostra o Sprite On Hit direito (sem rodar com o laser)")]
    public bool explodirNoChao = true;
    [Tooltip("Segundos que a explosão fica no ecrã")]
    public float duracaoExplosao = 0.35f;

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

    private float proximoDisparo;
    private SpriteRenderer meuSprite;
    private Transform jogador;

    // Ground onde a máquina está pousada (o laser ignora-o)
    [HideInInspector] public System.Collections.Generic.List<Collider2D> chaoIgnorado
        = new System.Collections.Generic.List<Collider2D>();

    void Start()
    {
        meuSprite = GetComponent<SpriteRenderer>();
        proximoDisparo = Time.time + atrasoInicial;

        // Sem 'Sprite On Hit' no Inspector: usa o lasers_5
        if (spriteOnHit == null)
        {
#if UNITY_EDITOR
            spriteOnHit = TeclasUI.CarregarNoEditor(CAMINHO_ON_HIT);
#else
            SpritesDosCaminhos lista = Resources.Load<SpritesDosCaminhos>(SpritesDosCaminhos.NOME);
            if (lista != null) spriteOnHit = lista.Procurar(CAMINHO_ON_HIT);
#endif
            if (spriteOnHit == null)
                Debug.LogWarning("[LaserFollow] Não encontrei a sprite '" + CAMINHO_ON_HIT + "'. Arrasta-a para o 'Sprite On Hit'.", this);
        }

        if (atravessarChaoDaMaquina)
            EncontrarChaoDaMaquina();

        if (spriteShot == null && spriteWay == null)
            Debug.LogWarning("[LaserFollow] Falta arrastar os sprites do laser (Shot / Way / OnHit)!", this);
    }

    // Procura os Ground que tocam na máquina
    void EncontrarChaoDaMaquina()
    {
        Bounds b;
        if (meuSprite != null) b = meuSprite.bounds;
        else b = new Bounds(transform.position, Vector3.one * 0.5f);
        b.Expand(new Vector3(0.2f, 0.2f, 100f)); // um pouco de folga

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

        if (!JogadorDentroDoAlcance())
            return;

        if (spriteShot != null || spriteWay != null)
            Disparar();

        proximoDisparo = Time.time + intervalo;
    }

    void Disparar()
    {
        Vector2 dir = DirecaoVetor();
        Vector3 origem = pontoDisparo != null ? pontoDisparo.position : transform.position;

        GameObject laser = new GameObject("Laser");
        laser.transform.position = origem;
        Sons.TocarEm(Sons.LASER, origem, 0.7f);
        laser.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        SpriteRenderer sr = laser.AddComponent<SpriteRenderer>();
        if (meuSprite != null)
        {
            sr.sortingLayerID = meuSprite.sortingLayerID;
            sr.sortingOrder = meuSprite.sortingOrder + 1;
        }

        BoxCollider2D col = laser.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        Rigidbody2D rb = laser.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        TiroLaserFollow tiro = laser.AddComponent<TiroLaserFollow>();
        tiro.Iniciar(this, dir);
    }

    Vector3 Origem()
    {
        return pontoDisparo != null ? pontoDisparo.position : transform.position;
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

    // Meio do corpo do jogador (para não apontar aos pés)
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

    // Direção da máquina até ao jogador
    public Vector2 DirecaoVetor()
    {
        Transform j = Jogador();
        if (j == null) return Vector2.left;

        Vector2 alvo = CentroJogador(j) - (Vector2)Origem();
        return alvo.sqrMagnitude > 0.0001f ? alvo.normalized : Vector2.left;
    }

    // Mostra o alcance na janela Scene (o Player tem de entrar no círculo)
    void OnDrawGizmosSelected()
    {
        Vector3 origem = pontoDisparo != null ? pontoDisparo.position : transform.position;
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireSphere(origem, alcance);
    }
}

// Comportamento de cada laser disparado (criado automaticamente pela máquina)
public class TiroLaserFollow : MonoBehaviour
{
    private LaserFollow maquina;
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private Rigidbody2D rb;

    private Vector3 origem;
    private float fimShot;
    private bool emViagem = false;
    private bool acertou = false;
    // Ground de onde o laser sai (o chão da máquina / onde nasce): só é atravessado enquanto o CENTRO do laser ainda está dentro dele.
    // Depois de sair dele, qualquer Ground (mesmo esse) volta a parar o laser.
    // O chão é detetado pela linha que o centro do laser percorre (a caixa do sprite é muito maior do que o desenho).
    private Vector2 posAnterior;
    private readonly System.Collections.Generic.List<Collider2D> groundDaSaida = new System.Collections.Generic.List<Collider2D>();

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

        // Estado 1: SHOT
        if (maquina.spriteShot != null)
            MudarSprite(maquina.spriteShot, maquina.tamanhoShot);
        else
            MudarSprite(maquina.spriteWay, maquina.tamanhoWay);
        fimShot = Time.time + maquina.duracaoShot;

        rb.linearVelocity = dir * maquina.velocidadeLaser;
    }

    void Update()
    {
        // som do laser a voar (para quando acerta)
        Sons.LoopEm(this, Sons.LASER_VOO, !acertou && maquina != null, transform.position, Sons.volumeLaserVoo);

        if (acertou || maquina == null) return;

        // Estado 2: WAY
        if (!emViagem && Time.time >= fimShot)
        {
            emViagem = true;
            if (maquina.spriteWay != null)
                MudarSprite(maquina.spriteWay, maquina.tamanhoWay);
        }

        // Chegou ao alcance máximo sem bater em nada
        if (Vector3.Distance(origem, transform.position) >= maquina.alcance)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (acertou || maquina == null) return;

        // Ignora a própria máquina
        if (other.transform.IsChildOf(maquina.transform))
            return;

        if (other.CompareTag("Player"))
        {
            PlayerMovement jogador = other.GetComponent<PlayerMovement>();
            if (jogador != null)
                jogador.TakeDamage(); // perde 1 vida (se chegar a 0, morre)

            Acertar();
        }
        else if (other.CompareTag("Ground"))
        {
            // O chão é tratado no FixedUpdate (pelo centro do laser), para bater no sítio certo
            return;
        }
    }

    // Estado 3: ON HIT
    void Acertar()
    {
        acertou = true;
        rb.linearVelocity = Vector2.zero;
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

    // Em cada passo de física segue a linha que a PONTA da frente do laser percorreu:
    // assim que a ponta entra num Ground, o laser pára aí (antes de o desenho passar para o outro lado)
    void FixedUpdate()
    {
        if (acertou || maquina == null) return;

        Vector2 atual = rb.position;
        // o centro já saiu do chão de onde nasceu? então esse chão volta a contar
        groundDaSaida.RemoveAll(c => c == null || !c.enabled || !c.OverlapPoint(atual));

        Vector2 ponta = atual + PontaRelativa();   // ponta da frente do desenho (o laser aponta para a direita do objeto)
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

    // Da posição do laser até à ponta da frente do desenho (segue o 'Comprimento Hitbox' e o pivot do sprite)
    Vector2 PontaRelativa()
    {
        if (sr == null || sr.sprite == null) return Vector2.zero;
        Bounds b = sr.sprite.bounds;   // em coordenadas do próprio laser
        Vector3 local = new Vector3(b.center.x + b.extents.x * maquina.comprimentoHitbox, b.center.y, 0f);
        return (Vector2)(transform.TransformPoint(local) - transform.position);
    }

    // Explosão no chão: mostra só o Sprite On Hit (lasers_5), direito, e depois desaparece
    void Explodir()
    {
        acertou = true;
        rb.linearVelocity = Vector2.zero;
        col.enabled = false;

        if (maquina.spriteOnHit == null) { Destroy(gameObject); return; }
        transform.rotation = Quaternion.identity;   // fica como no PNG (não roda com a direção do laser)
        MudarSprite(maquina.spriteOnHit, maquina.tamanhoOnHit);
        Destroy(gameObject, Mathf.Max(0.01f, maquina.duracaoExplosao));
    }

    void MudarSprite(Sprite novo, float tamanho)
    {
        if (novo == null) return;
        sr.sprite = novo;
        transform.localScale = Vector3.one * tamanho;
        // O collider acompanha o tamanho do novo sprite (só enquanto está ativo)
        if (col.enabled)
        {
            // hitbox fina: só a parte do feixe (ver 'Espessura Hitbox' / 'Comprimento Hitbox')
            col.size = new Vector2(novo.bounds.size.x * maquina.comprimentoHitbox, novo.bounds.size.y * maquina.espessuraHitbox);
            col.offset = novo.bounds.center;
        }
    }
}