using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public class Bateria : MonoBehaviour
{
    [Header("Quantidade")]
    public int quantidade = 1;

    [Header("Flutuar")]
    [Tooltip("Quanto sobe e desce")]
    public float alturaFlutuar = 0.15f;
    [Tooltip("Velocidade do sobe e desce")]
    public float velocidadeFlutuar = 2f;

    [Header("Brilho")]
    public Color corBrilho = new Color(0.3f, 1f, 0.6f, 1f);
    [Tooltip("Tamanho da auréola à volta da bateria")]
    public float tamanhoBrilho = 2.2f;
    [Tooltip("Velocidade do pulsar do brilho")]
    public float velocidadePulsar = 3f;
    [Tooltip("Também ilumina o cenário à volta (luz 2D do URP)")]
    public bool usarLuz2D = true;
    public float intensidadeLuz = 1f;
    public float raioLuz = 1.5f;

    [Header("Ao apanhar")]
    public float duracaoEfeito = 0.25f;

    private SpriteRenderer spriteRenderer;
    private SpriteRenderer brilho;
    private Light2D luz;
    private Vector3 posicaoInicial;
    private bool apanhada = false;
    private float desfasamento;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GetComponent<CircleCollider2D>().isTrigger = true;
    }

    void Start()
    {
        posicaoInicial = transform.position;

        // Cada bateria começa num ponto diferente da animação (não ficam todas iguais)
        desfasamento = Random.Range(0f, Mathf.PI * 2f);

        CriarBrilho();

        if (usarLuz2D)
            CriarLuz();
    }

    void Update()
    {
        if (apanhada) return;

        float t = Time.time + desfasamento;

        // Flutuar
        transform.position = posicaoInicial + Vector3.up * Mathf.Sin(t * velocidadeFlutuar) * alturaFlutuar;

        // Pulsar o brilho (0 a 1)
        float pulso = (Mathf.Sin(t * velocidadePulsar) + 1f) * 0.5f;

        if (brilho != null)
        {
            Color c = corBrilho;
            c.a = Mathf.Lerp(0.35f, 0.8f, pulso);
            brilho.color = c;
        }

        if (luz != null)
            luz.intensity = intensidadeLuz * Mathf.Lerp(0.6f, 1f, pulso);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (apanhada || !other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null) return;

        apanhada = true;
        player.AddBatteries(quantidade);
        Sons.Tocar(Sons.BATERIA);

        StartCoroutine(EfeitoApanhar());
    }

    // Cresce, sobe um pouco e desaparece
    IEnumerator EfeitoApanhar()
    {
        Vector3 escalaInicial = transform.localScale;
        Vector3 inicio = transform.position;
        float tempo = 0f;

        while (tempo < duracaoEfeito)
        {
            tempo += Time.deltaTime;
            float k = tempo / duracaoEfeito;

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

        Destroy(gameObject);
    }

    // ---------- Criação automática do brilho ----------

    void CriarBrilho()
    {
        GameObject go = new GameObject("Brilho");
        go.transform.SetParent(transform, false);

        brilho = go.AddComponent<SpriteRenderer>();
        brilho.sprite = CriarSpriteBrilho();
        brilho.color = corBrilho;
        brilho.sortingLayerID = spriteRenderer.sortingLayerID;
        brilho.sortingOrder = spriteRenderer.sortingOrder - 1; // atrás da bateria

        // Tamanho da auréola em relação ao tamanho da bateria
        float tamanhoBateria = Mathf.Max(spriteRenderer.sprite != null ? spriteRenderer.sprite.bounds.size.x : 1f,
                                         spriteRenderer.sprite != null ? spriteRenderer.sprite.bounds.size.y : 1f);
        float escala = tamanhoBateria * tamanhoBrilho / brilho.sprite.bounds.size.x;
        go.transform.localScale = Vector3.one * escala;
        brilhoEscalaBase = escala;

        // Centra o brilho no meio da bateria (mesmo que o pivot não esteja no centro)
        if (spriteRenderer.sprite != null)
            go.transform.localPosition = spriteRenderer.sprite.bounds.center;
    }

    private float brilhoEscalaBase = 1f;

    void LateUpdate()
    {
        // Aplica o pulsar por cima da escala base
        if (brilho != null && !apanhada)
        {
            float t = Time.time + desfasamento;
            float pulso = (Mathf.Sin(t * velocidadePulsar) + 1f) * 0.5f;
            brilho.transform.localScale = Vector3.one * brilhoEscalaBase * Mathf.Lerp(0.9f, 1.1f, pulso);
        }
    }

    // Desenha um círculo suave (mais forte no centro, transparente nas bordas)
    Sprite CriarSpriteBrilho()
    {
        int tamanho = 64;
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float centro = (tamanho - 1) / 2f;
        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(centro, centro)) / centro;
                float a = Mathf.Clamp01(1f - d);
                a = a * a; // suaviza as bordas
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), tamanho);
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