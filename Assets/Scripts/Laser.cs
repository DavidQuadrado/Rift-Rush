using UnityEngine;

// Põe este script na MÁQUINA que dispara lasers.
// De X em X segundos dispara um laser com 3 estados:
//   Shot  -> sprite logo a seguir ao disparo
//   Way   -> sprite enquanto viaja
//   OnHit -> sprite quando bate no Player ou no Ground
// Se o laser tocar no Player, o Player perde 1 vida.
public class Laser : MonoBehaviour
{
    public enum Direcao { Esquerda, Direita, Cima, Baixo }

    [Header("Sprites do laser (desenhados a apontar para a DIREITA)")]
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
    [Tooltip("Segundos que o sprite OnHit fica antes de o laser desaparecer")]
    public float duracaoOnHit = 0.2f;

    [Header("Laser")]
    [Tooltip("Para onde a máquina está virada (o laser vai sempre em linha reta)")]
    public Direcao direcao = Direcao.Baixo;
    [Tooltip("Largura da zona à frente da máquina. Só dispara quando o Player passa nessa zona.")]
    public float larguraDetecao = 1.5f;
    public float velocidadeLaser = 8f;
    [Tooltip("Distância máxima que o laser percorre antes de desaparecer")]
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

        if (atravessarChaoDaMaquina)
            EncontrarChaoDaMaquina();

        if (spriteShot == null && spriteWay == null)
            Debug.LogWarning("[Laser] Falta arrastar os sprites do laser (Shot / Way / OnHit)!", this);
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

        if (!JogadorNaLinha())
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

        TiroLaser tiro = laser.AddComponent<TiroLaser>();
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

    // true se o Player está na zona à frente da máquina (na linha do laser)
    bool JogadorNaLinha()
    {
        Transform j = Jogador();
        if (j == null) return false;

        // Usa o meio do corpo do jogador
        Vector2 posJogador = j.position;
        SpriteRenderer srJogador = j.GetComponent<SpriteRenderer>();
        if (srJogador != null) posJogador = srJogador.bounds.center;

        Vector2 dir = DirecaoVetor();
        Vector2 rel = posJogador - (Vector2)Origem();

        float frente = Vector2.Dot(rel, dir);                        // distância à frente da máquina
        float lado = Mathf.Abs(rel.x * dir.y - rel.y * dir.x);       // distância para o lado da linha

        return frente >= 0f && frente <= alcance && lado <= larguraDetecao * 0.5f;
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

    // Mostra a direção e o alcance na janela Scene
    void OnDrawGizmosSelected()
    {
        Vector3 origem = pontoDisparo != null ? pontoDisparo.position : transform.position;
        Gizmos.color = Color.red;
        Vector3 dir = DirecaoVetor();
        Gizmos.DrawLine(origem, origem + dir * alcance);

        // Zona de deteção: o Player tem de passar aqui dentro para a máquina disparar
        Vector3 centro = origem + dir * (alcance * 0.5f);
        bool horizontal = Mathf.Abs(dir.x) > 0.5f;
        Vector3 tamanho = horizontal
            ? new Vector3(alcance, larguraDetecao, 0f)
            : new Vector3(larguraDetecao, alcance, 0f);
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireCube(centro, tamanho);
    }
}

// Comportamento de cada laser disparado (criado automaticamente pela máquina)
public class TiroLaser : MonoBehaviour
{
    private Laser maquina;
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private Rigidbody2D rb;

    private Vector3 origem;
    private float fimShot;
    private bool emViagem = false;
    private bool acertou = false;

    public void Iniciar(Laser dono, Vector2 dir)
    {
        maquina = dono;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        origem = transform.position;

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
            // Atravessa o chão onde a máquina está pousada
            if (maquina.chaoIgnorado.Contains(other))
                return;

            // Atravessa o chão onde o laser nasceu (ponto de disparo dentro do chão)
            if (other.OverlapPoint(origem))
                return;

            Acertar();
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

    void MudarSprite(Sprite novo, float tamanho)
    {
        if (novo == null) return;
        sr.sprite = novo;
        transform.localScale = Vector3.one * tamanho;
        // O collider acompanha o tamanho do novo sprite (só enquanto está ativo)
        if (col.enabled)
        {
            col.size = novo.bounds.size;
            col.offset = novo.bounds.center;
        }
    }
}