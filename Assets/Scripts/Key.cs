using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Põe este script num ITEM do jogo (objeto com Sprite Renderer + Collider2D).
// Quando o jogador passa por cima, ganha a habilidade escolhida no Inspector.
// Salto Duplo e Dash ficam DESATIVADOS no início do jogo até o jogador apanhar a Key.
// Tem a mesma animação da Bateria (flutuar + brilho a pulsar + luz), mas com brilho branco.
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class Key : MonoBehaviour
{
    public enum Habilidade
    {
        SaltoDuplo,      // desbloqueia o salto duplo
        Dash,            // desbloqueia o dash
        Vida,            // recupera vida (Valor = quantas)
        VidaMaxima,      // aumenta a vida máxima (Valor = quantas)
        Baterias,        // dá baterias (Valor = quantas)
        Velocidade,      // anda mais depressa (Valor = quanto soma)
        ForcaSalto,      // salta mais alto (Valor = quanto soma)
        DashMaisRapido   // reduz o tempo de espera do dash (Valor = segundos a menos)
    }

    [Header("Habilidade")]
    public Habilidade habilidade = Habilidade.SaltoDuplo;
    [Tooltip("Quantidade (usado em Vida, Vida Maxima, Baterias, Velocidade, Forca Salto, Dash Mais Rapido)")]
    public float valor = 1f;
    [Tooltip("Segundos que o efeito dura (0 = para sempre). Só para Velocidade e Forca Salto.")]
    public float duracao = 0f;

    [Header("Aparência")]
    [Tooltip("Sprite do item (opcional, se vazio usa o do Sprite Renderer)")]
    public Sprite spriteItem;
    [Tooltip("Tamanho do item (0 = não mexe)")]
    public float tamanho = 0f;

    [Header("Flutuar")]
    public bool flutuar = true;
    [Tooltip("Quanto sobe e desce")]
    public float alturaFlutuar = 0.15f;
    [Tooltip("Velocidade do sobe e desce")]
    public float velocidadeFlutuar = 2f;

    [Header("Brilho")]
    public Color corBrilho = Color.white;
    [Tooltip("Tamanho da auréola à volta do item")]
    public float tamanhoBrilho = 2.2f;
    [Tooltip("Velocidade do pulsar do brilho")]
    public float velocidadePulsar = 3f;
    [Tooltip("Transparência mínima e máxima do brilho ao pulsar")]
    [Range(0f, 1f)] public float brilhoMinimo = 0.35f;
    [Range(0f, 1f)] public float brilhoMaximo = 0.8f;
    [Tooltip("Também ilumina o cenário à volta (luz 2D do URP)")]
    public bool usarLuz2D = true;
    public float intensidadeLuz = 1f;
    public float raioLuz = 1.5f;

    [Header("Ao apanhar")]
    [Tooltip("Duração do efeito de crescer, subir e desaparecer")]
    public float duracaoEfeito = 0.25f;
    [Tooltip("Texto ao apanhar (se vazio, é criado automaticamente)")]
    public string mensagem = "";
    public float duracaoMensagem = 2f;
    [Tooltip("Som ao apanhar (opcional)")]
    public AudioClip som;
    [Range(0f, 1f)] public float volume = 1f;

    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private SpriteRenderer brilho;
    private Light2D luz;
    private PlayerMovement jogador;

    private Vector3 posicaoInicial;
    private float desfasamento;
    private float brilhoEscalaBase = 1f;
    private bool apanhado = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Start()
    {
        if (spriteItem != null) spriteRenderer.sprite = spriteItem;
        if (tamanho > 0f) transform.localScale = new Vector3(tamanho, tamanho, 1f);

        posicaoInicial = transform.position;

        // Cada item começa num ponto diferente da animação
        desfasamento = Random.Range(0f, Mathf.PI * 2f);

        CriarBrilho();
        if (usarLuz2D) CriarLuz();

        DesativarHabilidadeNoInicio();
    }

    // O jogador começa SEM a habilidade que esta Key dá
    void DesativarHabilidadeNoInicio()
    {
        GameObject go = GameObject.FindGameObjectWithTag("Player");
        PlayerMovement p = go != null ? go.GetComponent<PlayerMovement>() : null;
        if (p == null) return;

        if (habilidade == Habilidade.SaltoDuplo) p.canDoubleJump = false;
        if (habilidade == Habilidade.Dash) p.canDash = false;
    }

    void Update()
    {
        if (apanhado) return;

        float t = Time.time + desfasamento;

        // Flutuar
        if (flutuar)
            transform.position = posicaoInicial + Vector3.up * Mathf.Sin(t * velocidadeFlutuar) * alturaFlutuar;

        // Pulsar o brilho (0 a 1)
        float pulso = (Mathf.Sin(t * velocidadePulsar) + 1f) * 0.5f;

        if (brilho != null)
        {
            Color c = corBrilho;
            c.a = Mathf.Lerp(brilhoMinimo, brilhoMaximo, pulso);
            brilho.color = c;
        }

        if (luz != null)
            luz.intensity = intensidadeLuz * Mathf.Lerp(0.6f, 1f, pulso);
    }

    void LateUpdate()
    {
        // O brilho cresce e encolhe um pouco ao pulsar
        if (brilho != null && !apanhado)
        {
            float t = Time.time + desfasamento;
            float pulso = (Mathf.Sin(t * velocidadePulsar) + 1f) * 0.5f;
            brilho.transform.localScale = Vector3.one * brilhoEscalaBase * Mathf.Lerp(0.9f, 1.1f, pulso);
        }
    }

    // ---------- Apanhar ----------

    void OnTriggerEnter2D(Collider2D other)
    {
        if (apanhado || !other.CompareTag("Player")) return;

        jogador = other.GetComponent<PlayerMovement>();
        if (jogador == null) return;

        Apanhar();
    }

    void Apanhar()
    {
        apanhado = true;
        col.enabled = false;

        string texto = AplicarHabilidade();
        Sons.Tocar(habilidade == Habilidade.Baterias ? Sons.BATERIA : Sons.HABILIDADE);
        jogador.ShowMessage(string.IsNullOrEmpty(mensagem) ? texto : mensagem, duracaoMensagem);

        if (som != null)
            AudioSource.PlayClipAtPoint(som, transform.position, volume);

        StartCoroutine(EfeitoApanhar());
    }

    // Cresce, sobe um pouco e desaparece (igual à Bateria)
    IEnumerator EfeitoApanhar()
    {
        Vector3 escalaInicial = transform.localScale;
        Vector3 inicio = transform.position;
        float tempo = 0f;

        while (tempo < duracaoEfeito)
        {
            tempo += Time.deltaTime;
            float k = Mathf.Clamp01(tempo / duracaoEfeito);

            transform.localScale = escalaInicial * (1f + k * 0.5f);
            transform.position = inicio + Vector3.up * k * 0.3f;

            Color c = spriteRenderer.color;
            c.a = 1f - k;
            spriteRenderer.color = c;

            if (brilho != null)
            {
                Color b = brilho.color;
                b.a *= 1f - k;
                brilho.color = b;
            }

            if (luz != null)
                luz.intensity = intensidadeLuz * (1f - k);

            yield return null;
        }

        // Esconde tudo
        spriteRenderer.enabled = false;
        if (brilho != null) brilho.enabled = false;
        if (luz != null) luz.enabled = false;

        // Se o efeito é temporário, espera antes de o tirar
        bool temporario = duracao > 0f &&
            (habilidade == Habilidade.Velocidade || habilidade == Habilidade.ForcaSalto);

        if (temporario)
        {
            yield return new WaitForSeconds(duracao);

            if (jogador != null)
            {
                if (habilidade == Habilidade.Velocidade) jogador.speed -= valor;
                if (habilidade == Habilidade.ForcaSalto) jogador.jumpForce -= valor;
                jogador.ShowMessage("O efeito acabou.", 1.5f);
            }
        }

        Destroy(gameObject);
    }

    // Aplica a habilidade e devolve o texto automático
    string AplicarHabilidade()
    {
        int quantos = Mathf.Max(1, Mathf.RoundToInt(valor));

        switch (habilidade)
        {
            case Habilidade.SaltoDuplo:
                jogador.UnlockDoubleJump();
                return "New Skill Unlocked - DOUBLE JUMP!";

            case Habilidade.Dash:
                jogador.canDash = true;
                return "New Skill Unlocked - DASH! ( PRESS - " + jogador.DashKeyName + ")";

            case Habilidade.Vida:
                jogador.health = Mathf.Min(jogador.health + quantos, jogador.maxHealth);
                return "+" + quantos + " vida";

            case Habilidade.VidaMaxima:
                jogador.maxHealth += quantos;
                jogador.health += quantos;
                return "Vida máxima +" + quantos + "!";

            case Habilidade.Baterias:
                jogador.AddBatteries(quantos);
                return "+" + quantos + " bateria" + (quantos > 1 ? "s" : "");

            case Habilidade.Velocidade:
                jogador.speed += valor;
                return "Mais velocidade!" + (duracao > 0f ? " (" + duracao + "s)" : "");

            case Habilidade.ForcaSalto:
                jogador.jumpForce += valor;
                return "Saltas mais alto!" + (duracao > 0f ? " (" + duracao + "s)" : "");

            case Habilidade.DashMaisRapido:
                jogador.dashCooldown = Mathf.Max(0f, jogador.dashCooldown - valor);
                return "Dash recarrega mais depressa!";
        }
        return "";
    }

    // ---------- Criação automática do brilho e da luz ----------

    void CriarBrilho()
    {
        GameObject go = new GameObject("Brilho");
        go.transform.SetParent(transform, false);

        brilho = go.AddComponent<SpriteRenderer>();
        brilho.sprite = CriarSpriteBrilho();
        brilho.color = corBrilho;
        brilho.sortingLayerID = spriteRenderer.sortingLayerID;
        brilho.sortingOrder = spriteRenderer.sortingOrder - 1; // atrás do item

        // Tamanho da auréola em relação ao tamanho do item
        Sprite s = spriteRenderer.sprite;
        float tamanhoItem = s != null ? Mathf.Max(s.bounds.size.x, s.bounds.size.y) : 1f;
        brilhoEscalaBase = tamanhoItem * tamanhoBrilho / brilho.sprite.bounds.size.x;
        go.transform.localScale = Vector3.one * brilhoEscalaBase;

        // Centra o brilho no meio do item (mesmo que o pivot não esteja no centro)
        if (s != null)
            go.transform.localPosition = s.bounds.center;
    }

    // Desenha um círculo suave (mais forte no centro, transparente nas bordas)
    Sprite CriarSpriteBrilho()
    {
        int t = 64;
        Texture2D tex = new Texture2D(t, t, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float centro = (t - 1) / 2f;
        for (int y = 0; y < t; y++)
        {
            for (int x = 0; x < t; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(centro, centro)) / centro;
                float a = Mathf.Clamp01(1f - d);
                a = a * a; // suaviza as bordas
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, t, t), new Vector2(0.5f, 0.5f), t);
    }

    void CriarLuz()
    {
        GameObject go = new GameObject("Luz");
        go.transform.SetParent(transform, false);
        if (spriteRenderer.sprite != null)
            go.transform.localPosition = spriteRenderer.sprite.bounds.center;

        luz = go.AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Point;
        luz.color = corBrilho;
        luz.intensity = intensidadeLuz;
        luz.pointLightOuterRadius = raioLuz;
        luz.pointLightInnerRadius = 0f;
    }
}