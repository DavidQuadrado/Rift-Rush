using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("Sprites do Checkpoint")]
    [Tooltip("Sprite no início do jogo (checkpoint partido)")]
    public Sprite checkpointQuebrado;
    [Tooltip("Sprite depois de carregar em E (checkpoint inteiro)")]
    public Sprite checkpointIntacto;

    [Header("Animator")]
    [Tooltip("Trigger do Animator que passa para a animação do checkpoint inteiro")]
    public string triggerAtivar = "Fix";

    [Header("Animações (só se NÃO usares um Animator Controller)")]
    [Tooltip("Animação ANTES de ativar (ex.: cap_part)")]
    public AnimationClip animacaoQuebrado;
    [Tooltip("Animação DEPOIS de ativar (ex.: cap_int)")]
    public AnimationClip animacaoIntacto;
    [Tooltip("Velocidade da animação (1 = normal, 2 = duas vezes mais rápida)")]
    public float velocidadeAnimacao = 1f;

    [Header("Interação")]
    [Tooltip("Ação do Input System usada para ativar (E / Button North)")]
    public string acaoAtivar = Controls.INTERACT;
    [Tooltip("Quantas baterias custa ativar este checkpoint")]
    public int custoBaterias = 2;
    [Tooltip("Arrasta para aqui a imagem TeclaE. O script cria o aviso automaticamente.")]
    public Sprite spriteTecla;
    [Tooltip("(Opcional) Reserva: só aparece se não houver sprite para este botão nos caminhos de TeclasUI.cs")]
    public Sprite spriteComando;
    [Tooltip("Tamanho da tecla no jogo")]
    public float tamanhoTecla = 4f;
    [Tooltip("Order in Layer da tecla (mais alto = mais à frente)")]
    public int ordemTecla = -1;
    [Tooltip("(Opcional) Objeto já feito para o aviso. Se vazio, é criado a partir da Sprite Tecla.")]
    public GameObject avisoTecla;
    [Tooltip("Distância da tecla acima do topo do checkpoint")]
    public float alturaAviso = 0.3f;

    [Header("Respawn")]
    [Tooltip("Opcional: ponto exato onde o jogador renasce. Se vazio, usa a posição do checkpoint.")]
    public Transform pontoRespawn;

    [Header("Debug")]
    public bool mostrarMensagens = true;

    // Último checkpoint ativado (acessível a partir de qualquer script)
    public static Vector3 ultimaPosicaoRespawn;
    public static bool existeCheckpointAtivo = false;

    private SpriteRenderer spriteRenderer;
    private bool jogadorPerto = false;
    private PlayerMovement jogador;
    private bool ativado = false;

    // true depois de o jogador ativar este checkpoint (usado pelo Portao)
    public bool Ativado => ativado;
    private Animator animator;
    private PlayableGraph grafo;
    private AnimationClipPlayable clipAtual;
    private bool usaController = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Garante que o collider funciona como zona (trigger)
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        // Começa PARTIDO. Se não puseste a sprite partida no Inspector, usa a que já está no objeto
        if (checkpointQuebrado == null)
            checkpointQuebrado = spriteRenderer.sprite;
        else
            spriteRenderer.sprite = checkpointQuebrado;

        if (checkpointIntacto == null && animacaoIntacto == null && GetComponent<Animator>() == null)
            Debug.LogWarning("[Checkpoint] Falta a animação 'Animacao Intacto' (ou a sprite 'Checkpoint Intacto') no Inspector!", this);

        // Cria o aviso da tecla automaticamente, se só deste a imagem
        if (avisoTecla == null && spriteTecla != null)
        {
            avisoTecla = new GameObject("AvisoTecla");
            avisoTecla.transform.SetParent(transform);
            avisoTecla.AddComponent<SpriteRenderer>().sprite = spriteTecla;
        }

        if (avisoTecla != null)
        {
            // Troca para o botão do comando quando se joga com gamepad
            if (avisoTecla.GetComponent<SpriteRenderer>() != null && avisoTecla.GetComponent<IconeInteracao>() == null)
                avisoTecla.AddComponent<IconeInteracao>().Configurar(spriteTecla, spriteComando, acaoAtivar);

            // Mantém o mesmo tamanho, seja qual for a escala do checkpoint
            float escalaPai = Mathf.Abs(transform.lossyScale.x);
            if (escalaPai > 0f)
                avisoTecla.transform.localScale = Vector3.one * (tamanhoTecla / escalaPai);
        }
        else
        {
            Debug.LogWarning("[Checkpoint] Arrasta a imagem TeclaE para o campo 'Sprite Tecla' para aparecer o aviso.", this);
        }

        // Põe o checkpoint ATRÁS do jogador
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
            if (playerSprite != null)
            {
                spriteRenderer.sortingLayerID = playerSprite.sortingLayerID;
                spriteRenderer.sortingOrder = playerSprite.sortingOrder - 1;
            }
        }
        else
        {
            Debug.LogWarning("[Checkpoint] Não encontrei nenhum objeto com a Tag 'Player'!", this);
        }

        // Ordem da tecla (campo 'Ordem Tecla' no Inspector)
        if (avisoTecla != null)
        {
            SpriteRenderer avisoSprite = avisoTecla.GetComponent<SpriteRenderer>();
            if (avisoSprite != null)
            {
                avisoSprite.sortingLayerID = spriteRenderer.sortingLayerID;
                avisoSprite.sortingOrder = ordemTecla;
            }
        }

        if (avisoTecla != null)
        {
            // Coloca a tecla centrada, logo acima do topo do checkpoint
            Bounds b = spriteRenderer.bounds;
            avisoTecla.transform.position = new Vector3(b.center.x, b.max.y + alturaAviso, transform.position.z);

            avisoTecla.SetActive(false);
        }

        // Se o Animator tem um Controller com o trigger, é ele que manda nas animações
        animator = GetComponent<Animator>();
        usaController = TemTrigger(animator, triggerAtivar);

        // Diagnóstico: diz na Console como o checkpoint vai animar
        if (animator == null)
            Debug.LogWarning("[Checkpoint] '" + name + "' NÃO tem componente Animator.", this);
        else if (animator.runtimeAnimatorController == null)
            Debug.LogWarning("[Checkpoint] '" + name + "' tem Animator mas o campo Controller está VAZIO.", this);
        else if (!usaController)
            Debug.LogWarning("[Checkpoint] O controller '" + animator.runtimeAnimatorController.name +
                             "' não tem o trigger '" + triggerAtivar + "'.", this);
        else
            Debug.Log("[Checkpoint] OK: usa o controller '" + animator.runtimeAnimatorController.name +
                      "' e o trigger '" + triggerAtivar + "'.", this);

        // Senão, toca o Animation Clip do checkpoint partido
        if (!usaController)
            TocarAnimacao(animacaoQuebrado);
    }

    void Update()
    {
        if (jogadorPerto && !ativado && Controls.WasPressed(acaoAtivar))
        {
            if (jogador == null)
            {
                AtivarCheckpoint();
            }
            else if (jogador.SpendBatteries(custoBaterias))
            {
                Sons.Tocar(Sons.GASTAR);
                AtivarCheckpoint();
                jogador.ShowMessage("New CheckPoint Activated! (-" + custoBaterias + " batteries)");
            }
            else
            {
                Sons.Tocar(Sons.SEM_BATERIAS);
                jogador.ShowMessage("Need " + custoBaterias + " batteries! (Own " + jogador.batteries + ")");
            }
        }

        // A velocidade pode ser mudada no Inspector durante o jogo
        if (usaController && animator != null)
            animator.speed = velocidadeAnimacao;
        else if (clipAtual.IsValid())
            clipAtual.SetSpeed(velocidadeAnimacao);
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

    void OnDestroy()
    {
        if (grafo.IsValid()) grafo.Destroy();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (mostrarMensagens)
            Debug.Log("[Checkpoint] Entrou na zona: " + other.name + " | Tag: " + other.tag);

        if (!other.CompareTag("Player")) return;

        jogadorPerto = true;
        jogador = other.GetComponent<PlayerMovement>();

        if (mostrarMensagens && !ativado)
            Debug.Log("[Checkpoint] Jogador perto. Carrega em " + Controls.KeyName(acaoAtivar) + " para ativar.");

        if (avisoTecla != null && !ativado)
            avisoTecla.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jogadorPerto = false;

        if (avisoTecla != null)
            avisoTecla.SetActive(false);
    }

    public void AtivarCheckpoint()
    {
        if (ativado) return;

        ativado = true;
        Sons.Tocar(Sons.CHECKPOINT);

        // Depois de carregar em E fica INTEIRO
        if (usaController)
            animator.SetTrigger(triggerAtivar);
        else if (animacaoIntacto != null)
            TocarAnimacao(animacaoIntacto);
        else if (checkpointIntacto != null)
            spriteRenderer.sprite = checkpointIntacto;
        else
            Debug.LogWarning("[Checkpoint] Ativado, mas não há animação nem sprite do checkpoint inteiro!", this);

        ultimaPosicaoRespawn = pontoRespawn != null ? pontoRespawn.position : transform.position;
        existeCheckpointAtivo = true;

        if (avisoTecla != null)
            avisoTecla.SetActive(false);

        Debug.Log("[Checkpoint] Checkpoint ativado em " + ultimaPosicaoRespawn);
    }
}