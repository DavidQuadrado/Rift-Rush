using UnityEngine;

// Põe este script no robot/trator.
// 1) No início do jogo cai até tocar no chão (Tag "Ground").
// 2) Depois anda para a frente e dá a volta quando chega ao fim do chão
//    ou quando encontra um Portal, um Checkpoint ou uma Parede.
// 3) Se tocar no Player, o Player morre.
// 4) As animações são 100% do Animator (o script não lhes mexe).
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Trator : MonoBehaviour
{
    public float velocidade = 2f;
    public bool comecaParaDireita = true;
    [Tooltip("Liga se o robot andar de marcha-atrás (sprite virado ao contrário)")]
    public bool inverterSprite = false;

    [Header("Queda")]
    public float gravidade = 20f;
    [Tooltip("Até que distância abaixo das rodas procura o chão")]
    public float alcanceChao = 0.3f;

    [Header("Obstáculos")]
    [Tooltip("Distância à frente a que deteta um Portal ou Checkpoint e dá a volta")]
    public float distanciaObstaculo = 0.1f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private float direcao;
    private float velocidadeQueda = 0f;
    private bool noChao = false;
    private bool aMexer = false;   // para o som do motor
    private GameObject[] obstaculos = new GameObject[0];

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        direcao = comecaParaDireita ? 1f : -1f;

        // O collider serve só para detetar o Player
        GetComponent<BoxCollider2D>().isTrigger = true;

        // Se tiver Rigidbody2D, é o script que o move (não a gravidade do Unity)
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void Start()
    {
        EncontrarObstaculos();
    }

    // Som do motor/passos enquanto anda
    void Update()
    {
        Sons.LoopEm(this, Sons.ROBO_MOTOR, aMexer, transform.position, Sons.volumeRobo);
    }

    void OnDisable()
    {
        Sons.Loop(this, Sons.ROBO_MOTOR, false);
    }

    void FixedUpdate()
    {
        aMexer = false;
        if (!noChao)
        {
            Cair();
            return;
        }

        // Se não há chão à frente, ou há um Portal/Checkpoint, dá a volta
        if (!PodeAndar(direcao))
        {
            direcao = -direcao;

            // Se também não pode andar para o outro lado, fica parado
            if (!PodeAndar(direcao))
                return;
        }

        Mover(Vector2.right * direcao * velocidade * Time.fixedDeltaTime);
        aMexer = true;
        spriteRenderer.flipX = (direcao < 0f) != inverterSprite;
    }

    // ---------- Queda inicial ----------

    void Cair()
    {
        velocidadeQueda += gravidade * Time.fixedDeltaTime;
        float passo = velocidadeQueda * Time.fixedDeltaTime;

        float distancia;
        if (HaChao(Lado.Centro, passo, out distancia))
        {
            // Encosta ao chão e começa a andar
            Mover(Vector2.down * distancia);
            noChao = true;
            velocidadeQueda = 0f;
        }
        else
        {
            Mover(Vector2.down * passo);
        }
    }

    // ---------- Matar o Player ----------

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement jogador = other.GetComponent<PlayerMovement>();
        if (jogador != null)
            jogador.Die();
    }

    // ---------- Ajudas ----------

    enum Lado { Esquerda, Centro, Direita }

    bool PodeAndar(float dir)
    {
        bool temChao = HaChao(dir > 0f ? Lado.Direita : Lado.Esquerda, alcanceChao, out _);
        return temChao && !HaObstaculo(dir);
    }

    // Guarda todos os Portais e Checkpoints da cena
    void EncontrarObstaculos()
    {
        var lista = new System.Collections.Generic.List<GameObject>();
        foreach (Portal p in FindObjectsByType<Portal>(FindObjectsSortMode.None))
            lista.Add(p.gameObject);
        foreach (Checkpoint c in FindObjectsByType<Checkpoint>(FindObjectsSortMode.None))
            lista.Add(c.gameObject);
        obstaculos = lista.ToArray();
    }

    // Vê se há um Portal ou Checkpoint logo à frente do robot
    // (compara com o desenho do objeto, por isso vira onde se vê o portal/checkpoint)
    bool HaObstaculo(float dir)
    {
        Bounds b = spriteRenderer.bounds;
        float frente = dir > 0f ? b.max.x : b.min.x;
        Bounds zona = new Bounds(
            new Vector3(frente + dir * distanciaObstaculo * 0.5f, b.center.y, transform.position.z),
            new Vector3(distanciaObstaculo, b.size.y * 0.8f, 100f));

        // Paredes (Tilemap "Paredes" com o componente Parede): dá a volta em vez de entrar nelas
        foreach (Collider2D c in Physics2D.OverlapBoxAll(zona.center, new Vector2(zona.size.x, zona.size.y), 0f))
        {
            if (c != null && c.GetComponentInParent<Parede>() != null)
                return true;
        }

        foreach (GameObject obj in obstaculos)
        {
            if (obj == null || !obj.activeInHierarchy) continue;

            Bounds limites;
            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            if (sr != null) limites = sr.bounds;
            else
            {
                Collider2D col = obj.GetComponent<Collider2D>();
                if (col == null) continue;
                limites = col.bounds;
            }

            if (zona.Intersects(limites))
                return true;
        }
        return false;
    }

    // Lança um raio para baixo a partir das rodas e vê se toca no Ground.
    // 'distancia' = quanto falta até ao chão.
    bool HaChao(Lado lado, float alcance, out float distancia)
    {
        Bounds b = spriteRenderer.bounds;
        float x = lado == Lado.Esquerda ? b.min.x : lado == Lado.Direita ? b.max.x : b.center.x;
        Vector2 origem = new Vector2(x, b.min.y + 0.05f);

        RaycastHit2D[] hits = Physics2D.RaycastAll(origem, Vector2.down, alcance + 0.05f);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.CompareTag("Ground"))
            {
                distancia = Mathf.Max(0f, hit.distance - 0.05f);
                return true;
            }
        }

        distancia = 0f;
        return false;
    }

    void Mover(Vector2 deslocamento)
    {
        if (rb != null)
            rb.MovePosition(rb.position + deslocamento);
        else
            transform.position += (Vector3)deslocamento;
    }

    // Mostra os sensores do chão na janela Scene
    void OnDrawGizmosSelected()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        Bounds b = sr.bounds;
        Gizmos.color = Color.yellow;
        Vector3 esq = new Vector3(b.min.x, b.min.y + 0.05f, 0f);
        Vector3 dir = new Vector3(b.max.x, b.min.y + 0.05f, 0f);
        Gizmos.DrawLine(esq, esq + Vector3.down * (alcanceChao + 0.05f));
        Gizmos.DrawLine(dir, dir + Vector3.down * (alcanceChao + 0.05f));

        // Zonas onde deteta Portal/Checkpoint
        Gizmos.color = Color.cyan;
        Vector3 tam = new Vector3(distanciaObstaculo, b.size.y * 0.8f, 0f);
        Gizmos.DrawWireCube(new Vector3(b.max.x + distanciaObstaculo * 0.5f, b.center.y, 0f), tam);
        Gizmos.DrawWireCube(new Vector3(b.min.x - distanciaObstaculo * 0.5f, b.center.y, 0f), tam);
    }
}