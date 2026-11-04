using UnityEngine;

// Portal final do nível.
// 1) O jogador chega perto e carrega em E com 2 baterias -> o portal é construído.
// 2) Depois de construído, o jogador atravessa-o -> o jogo termina.
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class Portal : MonoBehaviour
{
    private const KeyCode TECLA = KeyCode.E;
    private const int CUSTO_BATERIAS = 2;

    [Header("Sprites")]
    [Tooltip("Sprite antes de construir (se vazio, usa a que já está no objeto)")]
    public Sprite portalPorConstruir;
    [Tooltip("Sprite depois de construir")]
    public Sprite portalConstruido;

    [Header("Aviso da tecla E")]
    public Sprite spriteTecla;
    public float tamanhoTecla = 4f;

    private SpriteRenderer spriteRenderer;
    private GameObject avisoTecla;
    private PlayerMovement jogador;

    private bool jogadorPerto = false;
    private bool construido = false;
    private bool jogoTerminou = false;
    private float ladoAoConstruir; // -1 = jogador à esquerda, 1 = à direita

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (portalPorConstruir != null)
            spriteRenderer.sprite = portalPorConstruir;

        // Cria o aviso da tecla E por cima do portal
        if (spriteTecla != null)
        {
            avisoTecla = new GameObject("AvisoTecla");
            avisoTecla.transform.SetParent(transform);

            SpriteRenderer sr = avisoTecla.AddComponent<SpriteRenderer>();
            sr.sprite = spriteTecla;
            sr.sortingLayerID = spriteRenderer.sortingLayerID;
            sr.sortingOrder = spriteRenderer.sortingOrder + 1;

            float escalaPai = Mathf.Abs(transform.lossyScale.x);
            if (escalaPai > 0f)
                avisoTecla.transform.localScale = Vector3.one * (tamanhoTecla / escalaPai);

            Bounds b = spriteRenderer.bounds;
            avisoTecla.transform.position = new Vector3(b.center.x, b.max.y + 0.3f, transform.position.z);
            avisoTecla.SetActive(false);
        }
    }

    void Update()
    {
        if (construido || !jogadorPerto || jogador == null)
            return;

        if (Input.GetKeyDown(TECLA))
        {
            if (jogador.GastarBaterias(CUSTO_BATERIAS))
                Construir();
            else
                jogador.MostrarMensagem("Precisas de " + CUSTO_BATERIAS + " baterias! (tens " + jogador.baterias + ")");
        }
    }

    void Construir()
    {
        construido = true;

        if (portalConstruido != null)
            spriteRenderer.sprite = portalConstruido;

        if (avisoTecla != null)
            avisoTecla.SetActive(false);

        // Guarda de que lado está o jogador, para saber quando o atravessa
        ladoAoConstruir = Mathf.Sign(jogador.transform.position.x - transform.position.x);

        jogador.MostrarMensagem("Portal construído! Atravessa-o.");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jogadorPerto = true;
        jogador = other.GetComponent<PlayerMovement>();

        if (!construido && avisoTecla != null)
            avisoTecla.SetActive(true);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!construido || jogoTerminou || !other.CompareTag("Player")) return;

        // Termina quando o jogador passa para o outro lado do centro do portal
        float ladoAgora = Mathf.Sign(other.transform.position.x - transform.position.x);
        if (ladoAgora != ladoAoConstruir)
            TerminarJogo();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jogadorPerto = false;

        if (avisoTecla != null)
            avisoTecla.SetActive(false);
    }

    void TerminarJogo()
    {
        jogoTerminou = true;
        Time.timeScale = 0f; // congela o jogo
    }

    void OnGUI()
    {
        if (!jogoTerminou) return;

        // Fundo escuro
        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle estilo = new GUIStyle(GUI.skin.label);
        estilo.fontSize = 80;
        estilo.fontStyle = FontStyle.Bold;
        estilo.alignment = TextAnchor.MiddleCenter;
        estilo.normal.textColor = Color.yellow;

        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "FIM DO JOGO!", estilo);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}