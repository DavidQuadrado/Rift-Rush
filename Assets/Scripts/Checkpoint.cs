// =====================================================================
//  SCRIPT CHEKPOINT
// =====================================================================

using UnityEngine;

// =========================== Controlar Variaveis dentro do Engine ===========================

[RequireComponent(typeof(SpriteRenderer))][RequireComponent(typeof(Collider2D))][RequireComponent(typeof(Animator))]
public class Checkpoint : MonoBehaviour
{
    [Header("Animator")]
    [Tooltip("Trigger do Animator ")]
    public string triggerAtivar = "Fix";
    [Tooltip("Velocidade da animação")]
    public float velocidadeAnimacao = 1f; //  normal

    [Header("Interação")]
    [Tooltip("Ação do Input System usada para ativar (E / Button North)")]
    public string acaoAtivar = Controls.INTERACT;
    [Tooltip("Quantas baterias custa ativar este checkpoint")]
    public int custoBaterias = 2;
    [Tooltip("Sprite do E")]
    public Sprite spriteTecla;
    [Tooltip("(Opcional) Reserva: só aparece se não houver sprite para este botão nos caminhos de TeclasUI.cs")]
    public Sprite spriteComando;
    [Tooltip("Tamanho da tecla no jogo")]
    public float tamanhoTecla = 4f;
    [Tooltip("Ordem no Layer da tecla ")]
    public int ordemTecla = -1;
    [Tooltip("Distância da tecla acima do topo do checkpoint")]
    public float alturaAviso = 0.3f;

    [Header("Respawn")]
    [Tooltip("Opcional: ponto exato onde o jogador renasce. Se vazio, usa a posição do checkpoint.")]
    public Transform pontoRespawn;

// =========================== Variáveis ===========================

    public static Vector3 ultimaPosicaoRespawn; // guarda ultimo checkpoint
    public static bool existeCheckpointAtivo = false;
    private SpriteRenderer spriteRenderer;   
    private bool jogadorPerto = false;       
    private PlayerMovement jogador;          
    private bool ativado = false;
    public bool Ativado => ativado;
    private Animator animator;
    private bool temTrigger = false;
    private InteractionKey avisoTecla;   

// =========================== Eventos ===========================

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start() // Coloca o E em cima do Sprite
    {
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

        // Cria a tecla E por cima do checkpoint (depois de acertar a layer, para a tecla ficar na mesma)
        avisoTecla = InteractionKey.Criar(spriteRenderer, spriteTecla, spriteComando, acaoAtivar,
                                          tamanhoTecla, alturaAviso, ordemTecla);

        temTrigger = TemTrigger(animator, triggerAtivar);
    }

    void Update()
    {
        if (jogadorPerto && !ativado && Controls.WasPressed(acaoAtivar)) // Interações com a tecla E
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

        animator.speed = velocidadeAnimacao;
    }

    bool TemTrigger(Animator a, string nome) // verifica se tem trigger no Animator
    {
        if (a == null || a.runtimeAnimatorController == null || string.IsNullOrEmpty(nome))
            return false;
        foreach (AnimatorControllerParameter p in a.parameters)
            if (p.name == nome) return true;
        return false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;  

        jogadorPerto = true;
        jogador = other.GetComponent<PlayerMovement>();

        // Mostra a tecla E
        if (avisoTecla != null && !ativado)
            avisoTecla.Mostrar(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jogadorPerto = false;

        // Esconde a tecla E
        if (avisoTecla != null)
            avisoTecla.Mostrar(false);
    }

    public void AtivarCheckpoint()
    {
        if (ativado) return; 

        ativado = true;
        Sons.Tocar(Sons.CHECKPOINT);

        if (temTrigger)
            animator.SetTrigger(triggerAtivar);

        ultimaPosicaoRespawn = pontoRespawn != null ? pontoRespawn.position : transform.position; // ? (se sim)
        existeCheckpointAtivo = true;

        // Esconde a tecla E
        if (avisoTecla != null)
            avisoTecla.Mostrar(false);
    }
}