// =====================================================================
//  SCRIPT Portal
// =====================================================================

using UnityEngine;

// =========================== Controlar Variaveis dentro do Engine ===========================

[RequireComponent(typeof(SpriteRenderer))][RequireComponent(typeof(Collider2D))][RequireComponent(typeof(Animator))]
public class Portal : MonoBehaviour
{
    private const string ACAO_INTERAGIR = Controls.INTERACT;  // usa o InputActions
    private const int CUSTO_BATERIAS = 2; // Custo Portal

    [Header("Animator")]
    [Tooltip("Trigger do Animator Controller que muda a Sprite")]
    public string triggerConstruir = "Fix";   // nome do trigger no Animator Controller (PortalAnimator)
    [Tooltip("Velocidade da animação ")]
    public float velocidadeAnimacao = 1f;

    [Header("Aviso da tecla E")]
    public Sprite spriteTecla;              
    [Tooltip("(Opcional) Reserva: só aparece se não houver sprite para este botão nos caminhos de TeclasUI.cs")]
    public Sprite spriteComando;           
    public float tamanhoTecla = 4f;        
    [Tooltip("Distância da tecla no Eixo Y.")]
    public float alturaAviso = 0.3f;

    [Header("Atravessar")]
    [Tooltip("Segundos Para Ativar")]
    public float tempoAteAtravessar = 5f;

   // =========================== Variáveis ===========================

    private SpriteRenderer spriteRenderer;
    private InteractionKey avisoTecla;   // tecla E por cima do portal (criada pelo InteractionKey)
    private PlayerMovement jogador;        

    private bool jogadorPerto = false;     
    private bool construido = false;       
    private bool jogoTerminou = false;      
    private bool usaMenuVitoria = false;   
    private float ladoAoConstruir; 
    private float TempoParaAtravessar = 0f;    
    private bool avisouPronto = false;      
    private Animator animator;              
    private bool temTrigger = false;       

    // =========================== Eventos ===========================
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        GetComponent<Collider2D>().isTrigger = true; // apenas acorda quando trigger
    }

    void Start() // cria a bind acima do portal
    {
        // Tecla E por cima do portal, uma camada à frente dele
        avisoTecla = InteractionKey.Criar(spriteRenderer, spriteTecla, spriteComando, ACAO_INTERAGIR,
                                          tamanhoTecla, alturaAviso, spriteRenderer.sortingOrder + 1);

        temTrigger = TemTrigger(animator, triggerConstruir); // animação do animator

    }

    void Update()
    {
        animator.speed = velocidadeAnimacao;

        if (construido && !avisouPronto && tempoAteAtravessar > 0f && Time.time >= TempoParaAtravessar)
        {
            avisouPronto = true;
            if (jogador != null)
                jogador.ShowMessage("Portal is Ready to Use!");
        }

        if (construido || !jogadorPerto || jogador == null)
            return;

        if (Controls.WasPressed(ACAO_INTERAGIR))
        {
            if (jogador.SpendBatteries(CUSTO_BATERIAS)) // constroi se tiver baterias suficientes
            {
                Sons.Tocar(Sons.GASTAR);
                Construir();
            }
            else
            {
                Sons.Tocar(Sons.SEM_BATERIAS);
                jogador.ShowMessage("Need " + CUSTO_BATERIAS + " batteries! (Own " + jogador.batteries + ")");
            }
        }
    }

    // =========================== Eventos Costumizados ===========================
    bool TemTrigger(Animator a, string nome) // verdadeiro se tiver trigger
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

        if (temTrigger)
            animator.SetTrigger(triggerConstruir);

        if (avisoTecla != null)
            avisoTecla.Mostrar(false); // desativa a tecla E

        ladoAoConstruir = Mathf.Sign(jogador.transform.position.x - transform.position.x);

        TempoParaAtravessar = Time.time + tempoAteAtravessar;
        if (tempoAteAtravessar > 0f)
            jogador.ShowMessage("Building and Reseting Portal ... wait " + tempoAteAtravessar + " seconds.", tempoAteAtravessar);
        else
            jogador.ShowMessage("Portal is Ready to Use!");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        jogadorPerto = true;
        jogador = other.GetComponent<PlayerMovement>();

        if (!construido && avisoTecla != null)
            avisoTecla.Mostrar(true);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!construido || jogoTerminou || !other.CompareTag("Player")) return;

        float ladoAgora = Mathf.Sign(other.transform.position.x - transform.position.x);

        if (Time.time < TempoParaAtravessar)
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
            avisoTecla.Mostrar(false);
    }
        void TerminarJogo()
    {
        jogoTerminou = true;
        Sons.Tocar(Sons.PORTAL_ENTRAR);

        MenuVitoria vitoria = FindFirstObjectByType<MenuVitoria>();
        if (vitoria != null)
        {
            usaMenuVitoria = true;
            vitoria.Mostrar();
            return;
        }

        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;                    
    }
}