
// =====================================================================
//  SCRIPT BATERIA
// =====================================================================

using System.Collections;                    
using UnityEngine;
using UnityEngine.Rendering.Universal;   

// =========================== Controlar Variaveis dentro do Engine ===========================

[RequireComponent(typeof(SpriteRenderer))][RequireComponent(typeof(CircleCollider2D))]  
public class Bateria : MonoBehaviour
{

    [Header("Quantidade")]
    public int quantidade = 1;                 

    [Header("Flutuar")]
    [Tooltip("Altura Animação")]
    public float alturaFlutuar = 0.15f;        
    [Tooltip("Velocidade Animação")]
    public float velocidadeFlutuar = 2f;       

    [Header("Brilho")]
    public Color corBrilho = new Color(0.3f, 1f, 0.6f, 1f);   // cor verde
    [Tooltip("Tamanho da Sombra")]
    public float tamanhoBrilho = 2.2f;         
    [Tooltip("Velocidade Pulsar Sombra")]
    public float velocidadePulsar = 3f;        
    [Tooltip("Iluminar Cenário?")]
    public bool usarLuz2D = true;              
    public float intensidadeLuz = 1f;          
    public float raioLuz = 1.5f;              

    [Header("Ao Apanhar")]
    public float duracaoEfeito = 0.25f;       



// =========================== Variáveis ===========================

    private SpriteRenderer spriteRenderer;     
    private SpriteRenderer brilho;             
    private Light2D luz;                       
    private Vector3 posicaoInicial;            
    private bool apanhada = false;             
    private float desfasamento;       
    private float brilhoEscalaBase = 1f;

// =========================== Eventos ===========================

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GetComponent<CircleCollider2D>().isTrigger = true; // garante que o trigger está ativo 
    }

    void Start()
    {

        posicaoInicial = transform.position;

        desfasamento = Random.Range(0f, Mathf.PI * 2f); // randomiza a animação de flutuar

        CriarBrilho(); // adiciona a sombra á volta da bateria

        if (usarLuz2D) // ativa a luz 2D
            CriarLuz();
    }

    void Update()
    {
        if (apanhada) return;

        float t = Time.time + desfasamento;

        transform.position = posicaoInicial + Vector3.up * Mathf.Sin(t * velocidadeFlutuar) * alturaFlutuar; // faz a bateria suvbir e descer 

        float pulso = (Mathf.Sin(t * velocidadePulsar) + 1f) * 0.5f;

        if (brilho != null) // Sombra acompanha o pulso 
        {
            Color c = corBrilho;
            c.a = Mathf.Lerp(0.35f, 0.8f, pulso); // Transparência da sombra varia entre 35% e 80%
            brilho.color = c;
        }

        if (luz != null)
            luz.intensity = intensidadeLuz * Mathf.Lerp(0.6f, 1f, pulso); // Intensidade da luz varia entre 60% e 100%
    }
    
    void LateUpdate() // faz a sombra pulsar
    {
        if (brilho != null && !apanhada)
        {
            float t = Time.time + desfasamento;
            float pulso = (Mathf.Sin(t * velocidadePulsar) + 1f) * 0.5f;
            brilho.transform.localScale = Vector3.one * brilhoEscalaBase * Mathf.Lerp(0.9f, 1.1f, pulso);
        }
    }
  
  // =========================== Eventos Costumizados ===========================

    // Evento Trigger : Bateria collide com o jogador
    void OnTriggerEnter2D(Collider2D other)
    {
        if (apanhada || !other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>(); // verifica se o objeto é o jogador
        if (player == null) return;

        apanhada = true;                    
        player.AddBatteries(quantidade);    
        Sons.Tocar(Sons.BATERIA);           

        StartCoroutine(EfeitoApanhar()); // apaga a batteria
    }

    // Evento Efeito Apanhar: 
    IEnumerator EfeitoApanhar()
    {
        Vector3 escalaInicial = transform.localScale;
        Vector3 inicio = transform.position;
        float tempo = 0f;

        while (tempo < duracaoEfeito) 
        {
            tempo += Time.deltaTime;
            float k = tempo / duracaoEfeito;  

            transform.localScale = escalaInicial * (1f + k * 0.5f); // aumenta 1.5x
            transform.position = inicio + Vector3.up * k * 0.3f; // sobe 0.3 unidades

            Color c = spriteRenderer.color;
            c.a = 1f - k;
            spriteRenderer.color = c;

            // remove a sombra
            if (brilho != null)
            {
                Color b = brilho.color;
                b.a *= 1f - k;
                brilho.color = b;
            }

            // remove a luz
            if (luz != null)
                luz.intensity = intensidadeLuz * (1f - k);

            yield return null;           
        }

        // Efeito terminado: remove a bateria do nível
        Destroy(gameObject);
    }

// =========================== Funções Auxiliares ===========================

    // Cria um objeto filho "Brilho" 
    void CriarBrilho()
    {
        GameObject go = new GameObject("Brilho");
        go.transform.SetParent(transform, false);   

        brilho = go.AddComponent<SpriteRenderer>();
        brilho.sprite = CriarSpriteBrilho();        
        brilho.color = corBrilho;
        brilho.sortingLayerID = spriteRenderer.sortingLayerID;
        brilho.sortingOrder = spriteRenderer.sortingOrder - 1; // posiciona o brilho uma camada atrás da bateria

        float tamanhoBateria = Mathf.Max(spriteRenderer.sprite != null ? spriteRenderer.sprite.bounds.size.x : 1f,
                                         spriteRenderer.sprite != null ? spriteRenderer.sprite.bounds.size.y : 1f);

        float escala = tamanhoBateria * tamanhoBrilho / brilho.sprite.bounds.size.x;
        go.transform.localScale = Vector3.one * escala;
        brilhoEscalaBase = escala;                  

        // Centra o brilho no meio da bateria 
        if (spriteRenderer.sprite != null)
            go.transform.localPosition = spriteRenderer.sprite.bounds.center;
    }


    // Desenha um círculo sombra
    Sprite CriarSpriteBrilho()
    {
        int tamanho = 64;
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false); // 64x64 pix
        tex.wrapMode = TextureWrapMode.Clamp;     
        tex.filterMode = FilterMode.Bilinear;  

        float centro = (tamanho - 1) / 2f;
        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(centro, centro)) / centro;
                float a = Mathf.Clamp01(1f - d);  
                a = a * a; 
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));   // usa a corBrilho
            }
        }
        tex.Apply();   

        return Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), tamanho);
    }

    // Cria um objeto filho "Luz" 
    void CriarLuz()
    {
        GameObject go = new GameObject("Luz");
        go.transform.SetParent(transform, false);   
        if (spriteRenderer.sprite != null)
            go.transform.localPosition = spriteRenderer.sprite.bounds.center;   

        luz = go.AddComponent<Light2D>();
        luz.lightType = Light2D.LightType.Point;    // luz redonda
        luz.color = corBrilho;                      
        luz.intensity = intensidadeLuz;
        luz.pointLightOuterRadius = raioLuz;        
        luz.pointLightInnerRadius = 0f;            
    }
}