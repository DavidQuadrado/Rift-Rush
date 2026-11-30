using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Portal final do nível.
// 1) O jogador chega perto e carrega em E com 2 baterias -> o portal é construído.
// 2) Depois de construído, o jogador atravessa-o -> o jogo termina.
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class Portal : MonoBehaviour
{
    private const string ACAO_INTERAGIR = Controls.INTERACT;   // E / Button North
    private const int CUSTO_BATERIAS = 2;

    [Header("Sprites")]
    [Tooltip("Sprite antes de construir (se vazio, usa a que já está no objeto)")]
    public Sprite portalPorConstruir;
    [Tooltip("Sprite depois de construir")]
    public Sprite portalConstruido;

    [Header("Animator")]
    [Tooltip("Trigger do Animator que passa para a animação do portal construído")]
    public string triggerConstruir = "Fix";

    [Header("Animações (só se NÃO usares um Animator Controller)")]
    [Tooltip("Animação ANTES de construir (ex.: portal_part)")]
    public AnimationClip animacaoPorConstruir;
    [Tooltip("Animação DEPOIS de construir (ex.: port_int)")]
    public AnimationClip animacaoConstruido;
    [Tooltip("Velocidade da animação (1 = normal, 2 = duas vezes mais rápida)")]
    public float velocidadeAnimacao = 1f;

    [Header("Aviso da tecla E")]
    public Sprite spriteTecla;
    [Tooltip("(Opcional) Reserva: só aparece se não houver sprite para este botão nos caminhos de TeclasUI.cs")]
    public Sprite spriteComando;
    public float tamanhoTecla = 4f;
    [Tooltip("Distância da tecla acima do topo do portal (eixo Y). Podes mudar durante o Play para afinar.")]
    public float alturaAviso = 0.3f;

    [Header("Atravessar")]
    [Tooltip("Segundos depois de construir até o portal deixar ser atravessado")]
    public float tempoAteAtravessar = 3f;

    private SpriteRenderer spriteRenderer;
    private GameObject avisoTecla;
    private PlayerMovement jogador;

    private bool jogadorPerto = false;
    private bool construido = false;
    private bool jogoTerminou = false;
    private bool usaMenuVitoria = false;   // true = o ecrã de vitória trata do fim; o texto antigo nunca aparece
    private float ladoAoConstruir; // -1 = jogador à esquerda, 1 = à direita
    private float podeAtravessarEm = 0f;
    private bool avisouPronto = false;
    private Animator animator;
    private PlayableGraph grafo;
    private AnimationClipPlayable clipAtual;
    private bool usaController = false;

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
            // Troca para o botão do comando quando se joga com gamepad
            avisoTecla.AddComponent<IconeInteracao>().Configurar(spriteTecla, spriteComando, ACAO_INTERAGIR);
            sr.sortingLayerID = spriteRenderer.sortingLayerID;
            sr.sortingOrder = spriteRenderer.sortingOrder + 1;

            float escalaPai = Mathf.Abs(transform.lossyScale.x);
            if (escalaPai > 0f)
                avisoTecla.transform.localScale = Vector3.one * (tamanhoTecla / escalaPai);

            PosicionarAviso();
            avisoTecla.SetActive(false);
        }

        // Se o Animator tem um Controller com o trigger, é ele que manda nas animações
        animator = GetComponent<Animator>();
        usaController = TemTrigger(animator, triggerConstruir);

        // Diagnóstico: avisa na Console se falta alguma coisa
        if (animator == null)
            Debug.LogWarning("[Portal] '" + name + "' NÃO tem componente Animator.", this);
        else if (animator.runtimeAnimatorController == null)
            Debug.LogWarning("[Portal] '" + name + "' tem Animator mas o campo Controller está VAZIO.", this);
        else if (!usaController)
            Debug.LogWarning("[Portal] O controller '" + animator.runtimeAnimatorController.name +
                             "' não tem o trigger '" + triggerConstruir + "'.", this);

        // Senão, toca o Animation Clip do portal por construir
        if (!usaController)
            TocarAnimacao(animacaoPorConstruir);
    }

    // Põe a tecla centrada, acima do topo do portal, à distância 'Altura Aviso'
    void PosicionarAviso()
    {
        if (avisoTecla == null) return;
        Bounds b = spriteRenderer.bounds;
        avisoTecla.transform.position = new Vector3(b.center.x, b.max.y + alturaAviso, transform.position.z);
    }

    void Update()
    {
        // Atualiza a posição da tecla (assim a 'Altura Aviso' muda logo no Play)
        if (avisoTecla != null && avisoTecla.activeSelf)
            PosicionarAviso();

        // A velocidade pode ser mudada no Inspector durante o jogo
        if (usaController && animator != null)
            animator.speed = velocidadeAnimacao;
        else if (clipAtual.IsValid())
            clipAtual.SetSpeed(velocidadeAnimacao);

        // Avisa quando o portal fica pronto a atravessar
        if (construido && !avisouPronto && tempoAteAtravessar > 0f && Time.time >= podeAtravessarEm)
        {
            avisouPronto = true;
            if (jogador != null)
                jogador.ShowMessage("Portal pronto! Atravessa-o.");
        }

        if (construido || !jogadorPerto || jogador == null)
            return;

        if (Controls.WasPressed(ACAO_INTERAGIR))
        {
            if (jogador.SpendBatteries(CUSTO_BATERIAS))
            {
                Sons.Tocar(Sons.GASTAR);
                Construir();
            }
            else
            {
                Sons.Tocar(Sons.SEM_BATERIAS);
                jogador.ShowMessage("Precisas de " + CUSTO_BATERIAS + " baterias! (tens " + jogador.batteries + ")");
            }
        }
    }

    // ---------- Animação (Animator + Animation Clip) ----------

    // Toca um Animation Clip no Animator deste objeto (não precisa de Animator Controller)
    void TocarAnimacao(AnimationClip clip)
    {
        if (clip == null) return;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null) animator = gameObject.AddComponent<Animator>();
        }

        if (grafo.IsValid()) grafo.Destroy();
        clipAtual = AnimationPlayableUtilities.PlayClip(animator, clip, out grafo);
        clipAtual.SetSpeed(velocidadeAnimacao);
    }

    // true se o Animator tem um Controller com este trigger
    bool TemTrigger(Animator a, string nome)
    {
        if (a == null || a.runtimeAnimatorController == null || string.IsNullOrEmpty(nome))
            return false;
        foreach (AnimatorControllerParameter p in a.parameters)
            if (p.name == nome) return true;
        return false;
    }

    void Construir()
    {
        construido = true;
        Sons.Tocar(Sons.PORTAL_CONSTRUIR);

        if (usaController)
            animator.SetTrigger(triggerConstruir);
        else if (animacaoConstruido != null)
            TocarAnimacao(animacaoConstruido);
        else if (portalConstruido != null)
            spriteRenderer.sprite = portalConstruido;

        if (avisoTecla != null)
            avisoTecla.SetActive(false);

        // Guarda de que lado está o jogador, para saber quando o atravessa
        ladoAoConstruir = Mathf.Sign(jogador.transform.position.x - transform.position.x);

        podeAtravessarEm = Time.time + tempoAteAtravessar;
        if (tempoAteAtravessar > 0f)
            jogador.ShowMessage("Portal a ligar... espera " + tempoAteAtravessar + " segundos.", tempoAteAtravessar);
        else
            jogador.ShowMessage("Portal construído! Atravessa-o.");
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

        float ladoAgora = Mathf.Sign(other.transform.position.x - transform.position.x);

        // Ainda não passou o tempo: o portal não deixa atravessar.
        // Vai guardando o lado do jogador, para só contar uma travessia feita DEPOIS do tempo.
        if (Time.time < podeAtravessarEm)
        {
            ladoAoConstruir = ladoAgora;
            return;
        }

        // Termina quando o jogador passa para o outro lado do centro do portal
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
        Sons.Tocar(Sons.PORTAL_ENTRAR);

        // Se a cena tiver o ecrã de vitória (VictoryMenu), é ele que aparece
        MenuVitoria vitoria = FindFirstObjectByType<MenuVitoria>();
        if (vitoria != null)
        {
            usaMenuVitoria = true;
            vitoria.Mostrar();
            return;
        }

        Time.timeScale = 0f; // congela o jogo
    }

    void OnGUI()
    {
        if (!jogoTerminou || usaMenuVitoria) return;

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
        if (grafo.IsValid()) grafo.Destroy();
    }
}