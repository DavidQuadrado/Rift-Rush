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

    [Header("Hitbox do laser")]
    [Tooltip("Altura da hitbox, em relação à altura da imagem do laser (1 = imagem toda). " +
             "O feixe ocupa só ~15-20% da imagem, por isso 0.2 fica justo ao desenho.")]
    [Range(0.02f, 1f)] public float espessuraHitbox = 0.2f;
    [Tooltip("Comprimento da hitbox, em relação ao comprimento da imagem do laser (1 = imagem toda)")]
    [Range(0.05f, 1f)] public float comprimentoHitbox = 0.9f;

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

    private float proximoDisparo;
    private SpriteRenderer meuSprite;
    private Transform jogador;
    private Animator animator;
    private bool temTriggerDisparo;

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

        // Animator da máquina (opcional)
        animator = GetComponent<Animator>();
        if (animator != null && animator.runtimeAnimatorController != null && !string.IsNullOrEmpty(triggerDisparo))
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == triggerDisparo) temTriggerDisparo = true;

            if (!temTriggerDisparo)
                Debug.LogWarning("[Laser] O Animator não tem o trigger '" + triggerDisparo + "'.", this);
        }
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
        {
            // Animação de disparo da máquina
            if (temTriggerDisparo)
                animator.SetTrigger(triggerDisparo);

            // O laser sai logo, ou um pouco depois para bater certo com a animação
            if (atrasoLaser > 0f)
                StartCoroutine(DispararDepois(atrasoLaser));
            else
                Disparar();
        }

        proximoDisparo = Time.time + intervalo;
    }

    System.Collections.IEnumerator DispararDepois(float segundos)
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

        // O desenho fica num objeto filho, para poder ser centrado no ponto de saída
        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(laser.transform, false);

        SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();

        // Sorting Layer (desenho)
        if (!string.IsNullOrEmpty(sortingLayer))
            sr.sortingLayerName = sortingLayer;
        else if (meuSprite != null)
            sr.sortingLayerID = meuSprite.sortingLayerID;
        sr.sortingOrder = ordemDesenho;

        // Layer de física
        if (!string.IsNullOrEmpty(layerFisica))
        {
            int layer = LayerMask.NameToLayer(layerFisica);
            if (layer >= 0)
            {
                laser.layer = layer;
                visual.layer = layer;
            }
            else
            {
                Debug.LogWarning("[Laser] Não existe a layer '" + layerFisica + "'. Cria-a em Edit > Project Settings > Tags and Layers.", this);
            }
        }

        BoxCollider2D col = laser.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        Rigidbody2D rb = laser.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; // movimento suave

        TiroLaser tiro = laser.AddComponent<TiroLaser>();
        tiro.Iniciar(this, dir);
    }

    // Ponto de onde o laser sai
    Vector3 Origem()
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

    // Retângulo à frente da máquina, na linha do laser
    Bounds ZonaDetecao()
    {
        Vector3 dir = DirecaoVetor();
        Vector3 centro = Origem() + dir * (alcance * 0.5f);
        bool horizontal = Mathf.Abs(dir.x) > 0.5f;
        Vector3 tamanho = horizontal
            ? new Vector3(alcance, larguraDetecao, 1000f)
            : new Vector3(larguraDetecao, alcance, 1000f);
        return new Bounds(centro, tamanho);
    }

    // true se QUALQUER parte do Player está na linha do laser
    // (ex.: com Direcao = Baixo, basta o Player estar por baixo da máquina, no mesmo eixo)
    bool JogadorNaLinha()
    {
        Transform j = Jogador();
        if (j == null) return false;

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

    // Mostra a direção e o alcance na janela Scene
    void OnDrawGizmosSelected()
    {
        Vector3 origem = Origem();
        Gizmos.color = Color.red;
        Vector3 dir = DirecaoVetor();
        Gizmos.DrawLine(origem, origem + dir * alcance);

        // Ponto de saída do laser
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origem, 0.15f);
        Gizmos.DrawLine(origem + Vector3.left * 0.25f, origem + Vector3.right * 0.25f);
        Gizmos.DrawLine(origem + Vector3.down * 0.25f, origem + Vector3.up * 0.25f);

        // Zona de deteção: o Player tem de passar aqui dentro para a máquina disparar
        Bounds zona = ZonaDetecao();
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireCube(zona.center, new Vector3(zona.size.x, zona.size.y, 0f));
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
    private Vector2 velocidade;
    private float fimShot;
    private float fimSemFisica;
    private bool emViagem = false;
    private bool acertou = false;
    private bool fisicaLigada = false;
    // ponta da frente do laser no passo anterior (o chão é detetado pela linha que a ponta percorre)
    private Vector2 pontaAnterior;
    private bool temPontaAnterior = false;

    public void Iniciar(Laser dono, Vector2 dir)
    {
        maquina = dono;
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        origem = transform.position;
        velocidade = dir * maquina.velocidadeLaser;

        // Estado 1: SHOT
        if (maquina.spriteShot != null)
            MudarSprite(maquina.spriteShot, maquina.tamanhoShot);
        else
            MudarSprite(maquina.spriteWay, maquina.tamanhoWay);
        fimShot = Time.time + maquina.duracaoShot;

        // Primeiros instantes sem física: anda "à mão" e não bate em nada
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
        rb.position = transform.position;
        rb.linearVelocity = velocidade;
    }

    void Update()
    {
        // som do laser a voar (para quando acerta)
        Sons.LoopEm(this, Sons.LASER_VOO, !acertou && maquina != null, transform.position, Sons.volumeLaserVoo);

        if (acertou || maquina == null) return;

        // Sem física: move o laser diretamente
        if (!fisicaLigada)
        {
            transform.position += (Vector3)(velocidade * Time.deltaTime);
            if (Time.time >= fimSemFisica)
                LigarFisica();
        }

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
            // O chão é tratado no FixedUpdate, pela ponta da frente do laser (bate antes de o desenho atravessar)
            return;
        }
    }

    // Em cada passo de física segue a linha que a PONTA da frente do laser percorreu:
    // assim que a ponta entra num Ground, o laser pára aí e mostra o OnHit nesse ponto
    void FixedUpdate()
    {
        if (acertou || maquina == null || !fisicaLigada) return;

        Vector2 ponta = Ponta();
        if (!temPontaAnterior)
        {
            pontaAnterior = transform.position;   // 1.º passo: do centro até à ponta
            temPontaAnterior = true;
        }

        float maisPerto = float.MaxValue;
        Vector2 ponto = ponta;
        foreach (RaycastHit2D h in Physics2D.LinecastAll(pontaAnterior, ponta))
        {
            Collider2D c = h.collider;
            if (c == null || c.isTrigger || !c.CompareTag("Ground")) continue;
            if (c.transform.IsChildOf(maquina.transform)) continue;
            if (maquina.chaoIgnorado.Contains(c)) continue;   // chão onde a máquina está pousada
            if (c.OverlapPoint(origem)) continue;              // chão onde o laser nasceu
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

    // Ponta da frente do desenho do laser, no mundo (segue o 'Comprimento Hitbox', o centrar e o ajuste do desenho)
    Vector2 Ponta()
    {
        if (sr == null || sr.sprite == null) return transform.position;
        Bounds b = sr.sprite.bounds;   // em coordenadas do objeto do desenho
        Vector3 localDesenho = new Vector3(b.center.x + b.extents.x * maquina.comprimentoHitbox, b.center.y, 0f);
        return sr.transform.TransformPoint(localDesenho);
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

        // Centra o desenho no ponto do laser (o pivot do sprite deixa de importar)
        bool centrar = maquina != null && maquina.centrarSprite;
        Vector3 local = centrar ? -novo.bounds.center : Vector3.zero;

        // Ajuste manual do desenho (em coordenadas do mundo: X = lados, Y = cima/baixo)
        if (maquina != null && maquina.ajusteDesenho != Vector2.zero)
            local += transform.InverseTransformVector(maquina.ajusteDesenho);

        sr.transform.localPosition = local;

        // O collider acompanha o tamanho do novo sprite (só enquanto está ativo)
        if (col.enabled)
        {
            // hitbox fina: só a parte do feixe (ver 'Espessura Hitbox' / 'Comprimento Hitbox')
            col.size = new Vector2(novo.bounds.size.x * maquina.comprimentoHitbox, novo.bounds.size.y * maquina.espessuraHitbox);
            col.offset = centrar ? Vector2.zero : (Vector2)novo.bounds.center;
        }
    }
}