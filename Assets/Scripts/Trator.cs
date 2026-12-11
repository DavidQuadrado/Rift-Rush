// =====================================================================
//  SCRIPT Trator/Robo - anda enquanto detetar chao e nao houver impedições
// =====================================================================

using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))][RequireComponent(typeof(BoxCollider2D))]
public class Trator : MonoBehaviour
{
    public float velocidade = 2f;
    public bool comecaParaDireita = true;  

    [Header("Queda")]
    [Tooltip("Aceleração da queda no início do jogo, até tocar no chão (Tag Ground)")]
    public float gravidade = 20f;

    [Header("Chão")]
    [Tooltip("Até que distância abaixo das rodas procura o chão")]
    public float alcanceChao = 0.3f;

    [Header("Obstáculos")]
    [Tooltip("Distância à frente a que deteta um Portal ou Checkpoint e dá a volta")]
    public float distanciaObstaculo = 0.1f;

    // =========================== Variáveis ===========================

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private float direcao;
    private float velocidadeQueda = 0f;   // aumenta enquanto cai (como a gravidade real)
    private bool noChao = false;          // false = ainda está a cair; true = já anda
    private bool aMexer = false;
    private GameObject[] obstaculos = new GameObject[0];

    // =========================== Eventos ===========================

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        direcao = comecaParaDireita ? 1f : -1f;

        GetComponent<BoxCollider2D>().isTrigger = true;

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

        // cai até atingir o chao 
        if (!noChao)
        {
            Cair();
            return;
        }

        if (!PodeAndar(direcao))
        {
            direcao = -direcao;

            if (!PodeAndar(direcao))
                return;
        }

        Mover(Vector2.right * direcao * velocidade * Time.fixedDeltaTime); // robo anda
        aMexer = true;

        spriteRenderer.flipX = direcao < 0f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement jogador = other.GetComponent<PlayerMovement>();
        if (jogador != null)
            jogador.Die(); // mata o player
    }

    // =========================== Funções ===========================

    // Apenas acontece no inicio  porque o sprite é colocado no ar
    void Cair()
    {
        velocidadeQueda += gravidade * Time.fixedDeltaTime;
        float passo = velocidadeQueda * Time.fixedDeltaTime;   // valor da descida

        float distancia;
        if (HaChao(Lado.Centro, passo, out distancia))
        {
            Mover(Vector2.down * distancia);
            noChao = true;
            velocidadeQueda = 0f;
        }
        else
        {
            Mover(Vector2.down * passo);   // desce
        }
    }

    enum Lado { Esquerda, Centro, Direita }
    bool PodeAndar(float dir)
    {
        bool temChao = HaChao(dir > 0f ? Lado.Direita : Lado.Esquerda);
        return temChao && !TemObstaculo(dir);
    }

    void EncontrarObstaculos()
    {
        var lista = new System.Collections.Generic.List<GameObject>();
        foreach (Portal p in FindObjectsByType<Portal>(FindObjectsSortMode.None))
            lista.Add(p.gameObject);
        foreach (Checkpoint c in FindObjectsByType<Checkpoint>(FindObjectsSortMode.None))
            lista.Add(c.gameObject);
        obstaculos = lista.ToArray();
    }

    bool TemObstaculo(float dir)
    {
        Bounds b = spriteRenderer.bounds;
        float frente = dir > 0f ? b.max.x : b.min.x; 
        Bounds zona = new Bounds(
            new Vector3(frente + dir * distanciaObstaculo * 0.5f, b.center.y, transform.position.z),
            new Vector3(distanciaObstaculo, b.size.y * 0.8f, 100f));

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

    bool HaChao(Lado lado) // há chao ?
    {
        return HaChao(lado, alcanceChao, out _);
    }

    bool HaChao(Lado lado, float alcance, out float distancia) // faz um raycast para baixo e ve se encontra o chão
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

        Gizmos.color = Color.cyan;
        Vector3 tam = new Vector3(distanciaObstaculo, b.size.y * 0.8f, 0f);
        Gizmos.DrawWireCube(new Vector3(b.max.x + distanciaObstaculo * 0.5f, b.center.y, 0f), tam);
        Gizmos.DrawWireCube(new Vector3(b.min.x - distanciaObstaculo * 0.5f, b.center.y, 0f), tam);
    }
}