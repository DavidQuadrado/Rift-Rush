// =====================================================================
//  SCRIPT Portao
// =====================================================================

using System.Collections;   
using UnityEngine;


[RequireComponent(typeof(SpriteRenderer))][RequireComponent(typeof(BoxCollider2D))][RequireComponent(typeof(Animator))]
public class Portao : MonoBehaviour
{
    [Header("Interação")]
    [Tooltip("Ação do Input System usada para abrir")]
    public string acaoAbrir = Controls.INTERACT;
    [Tooltip("Quantas baterias custa abrir")]
    public int custoBaterias = 2;
    [Tooltip("Distância de Interação")]
    public float alcance = 1f;

    [Header("Checkpoint")]
    [Tooltip("Portão só abre após ativar o checkpoint")]
    public bool precisaCheckpoint = true;
    [Tooltip("Checkpoint que tem de estar ativo.")]
    public Checkpoint checkpointAnterior;

    [Header("Aviso da tecla E")]
    [Tooltip("Sprite da tecla")]
    public Sprite spriteTecla;
    [Tooltip("(Opcional) Reserva: só aparece se não houver sprite para este botão nos caminhos de TeclasUI.cs")]
    public Sprite spriteComando;
    [Tooltip("Tamanho da tecla no jogo")]
    public float tamanhoTecla = 4f;
    [Tooltip("Distância da tecla acima do topo do portão")]
    public float alturaAviso = 0.3f;
    [Tooltip("Order in Layer da tecla")]
    public int ordemTecla = 20;

    [Header("Colisão")]
    [Tooltip("Ligado = o tamanho do collider acompanha o desenho do portão fechado")]
    public bool ajustarColisor = true;
    [Tooltip("Ligado = fechado conta como chão (o jogador pode estar em cima, ex.: alçapão). Usa a tag Ground.")]
    public bool contaComoChao = true;
    [Tooltip("Ligado = enquanto está fechado, os robôs dão a volta quando chegam ao portão")]
    public bool robosDaoVolta = true;

    public enum QuandoRetirarColisao { DepoisDeXSegundos, NoFimDaAnimacao }

    [Header("Quando o jogador pode passar")]
    [Tooltip("DepoisDeXSegundos = tu escolhes o tempo em 'Tempo Retirar Colisao'.\nNoFimDaAnimacao = espera que a animação de abrir acabe (+ 'Espera Extra').")]
    public QuandoRetirarColisao retirarColisao = QuandoRetirarColisao.DepoisDeXSegundos;
    [Tooltip("Segundos desde que carregas em E até o portão deixar de ser sólido (modo DepoisDeXSegundos)")]
    [Min(0f)] public float tempoRetirarColisao = 1f;  
    [Tooltip("Segundos extra depois da animação acabar (modo NoFimDaAnimacao)")]
    [Min(0f)] public float esperaExtra = 0f;

    [Header("Animator")]
    [Tooltip("Trigger do Animator que passa para a animação de abrir")]
    public string triggerAbrir = "Abrir";

    [Header("Som (opcional)")]
    public AudioClip somAbrir;                // som extra, além do Sons.PORTAO_ABRIR
    [Range(0f, 1f)] public float volume = 1f; // [Range] = aparece como slider no Inspector

    // =========================== Variáveis ===========================

    private SpriteRenderer spriteRenderer;    
    private BoxCollider2D colisor;           
    private Animator animator;
    private bool temTrigger = false;
    private InteractionKey avisoTecla;   // tecla E por cima do portão (criada pelo InteractionKey)
    private PlayerMovement jogador;
    private Collider2D colisorJogador;
    private bool jogadorPerto = false;
    private bool aberto = false;

    public bool EstaAberto => aberto;

    // =========================== Eventos ===========================

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        colisor = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        temTrigger = TemTrigger(animator, triggerAbrir);

        colisor.isTrigger = false;
        colisor.enabled = true;

        if (ajustarColisor && spriteRenderer.sprite != null)
        {
            colisor.offset = spriteRenderer.sprite.bounds.center;
            colisor.size = spriteRenderer.sprite.bounds.size;
        }

        if (contaComoChao && gameObject.CompareTag("Untagged"))
            gameObject.tag = "Ground";

        if (robosDaoVolta && GetComponent<Parede>() == null)
            gameObject.AddComponent<Parede>();

        GameObject go = GameObject.FindGameObjectWithTag("Player");
        if (go != null)
        {
            jogador = go.GetComponent<PlayerMovement>();
            colisorJogador = go.GetComponent<Collider2D>();
        }

        if (precisaCheckpoint && checkpointAnterior == null)
            checkpointAnterior = ProcurarCheckpointAnterior();

        // Cria a tecla E por cima do portão
        avisoTecla = InteractionKey.Criar(spriteRenderer, spriteTecla, spriteComando, acaoAbrir,
                                          tamanhoTecla, alturaAviso, ordemTecla);
    }

    void Update()
    {
        if (aberto) return;  

        bool perto = false;
        if (colisorJogador != null && colisorJogador.enabled)
        {
            Bounds zona = spriteRenderer.bounds;
            zona.Expand(new Vector3(alcance * 2f, alcance * 2f, 100f));   
            perto = zona.Intersects(colisorJogador.bounds);
        }

        if (perto != jogadorPerto)
        {
            jogadorPerto = perto;
            if (avisoTecla != null) avisoTecla.Mostrar(perto); 
        }

        if (jogadorPerto && Controls.WasPressed(acaoAbrir))
        {
            if (jogador == null)
            {
                Abrir();
            }
            else
            {
                bool bateriasOk = jogador.batteries >= custoBaterias;
                bool checkpointOk = !precisaCheckpoint || checkpointAnterior == null || checkpointAnterior.Ativado;

                if (bateriasOk && checkpointOk && jogador.SpendBatteries(custoBaterias))
                {
                    Sons.Tocar(Sons.GASTAR);
                    Abrir();
                    jogador.ShowMessage("Gate Opening! (-" + custoBaterias + " batteries)");
                }
                else
                {
                    string msg = "";
                    if (!bateriasOk)
                        msg = "Need " + custoBaterias + " batteries to open the gate! (Missing " + (custoBaterias - jogador.batteries) + ")";
                    if (!checkpointOk)
                        msg += (msg != "" ? "\n" : "") + "Need Activate CheckPoint!"; 
                    Sons.Tocar(Sons.SEM_BATERIAS);
                    jogador.ShowMessage(msg);
                }
            }
        }
    }

    // =========================== Funções ===========================
    Checkpoint ProcurarCheckpointAnterior()
    {
        Checkpoint melhor = null, maisPerto = null;
        float distMelhor = float.MaxValue, distPerto = float.MaxValue;
        float x = transform.position.x;

        foreach (Checkpoint c in FindObjectsByType<Checkpoint>(FindObjectsSortMode.None))
        {
            float d = Mathf.Abs(c.transform.position.x - x);
            if (c.transform.position.x <= x && d < distMelhor) { melhor = c; distMelhor = d; }

            float d2 = Vector2.Distance(c.transform.position, transform.position);
            if (d2 < distPerto) { maisPerto = c; distPerto = d2; }
        }

        return melhor != null ? melhor : maisPerto;
    }

    public void Abrir()
    {
        if (aberto) return;   
        aberto = true;
        Sons.Tocar(Sons.PORTAO_ABRIR);

        if (temTrigger)
            animator.SetTrigger(triggerAbrir);

        StartCoroutine(DesativarDepoisDaAnimacao());

        if (avisoTecla != null) avisoTecla.Mostrar(false);

        if (somAbrir != null)
            AudioSource.PlayClipAtPoint(somAbrir, transform.position, volume);
    }

    IEnumerator DesativarDepoisDaAnimacao()
    {
        if (retirarColisao == QuandoRetirarColisao.DepoisDeXSegundos)
        {
            if (tempoRetirarColisao > 0f)
                yield return new WaitForSeconds(tempoRetirarColisao);
        }
        else if (temTrigger)
        {
            int estadoInicial = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
            float limite = Time.time + 10f;
            yield return null;

            while (Time.time < limite &&
                   (animator.IsInTransition(0) || animator.GetCurrentAnimatorStateInfo(0).fullPathHash == estadoInicial))
                yield return null;

            while (Time.time < limite && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                yield return null;
        }

        if (retirarColisao == QuandoRetirarColisao.NoFimDaAnimacao && esperaExtra > 0f)
            yield return new WaitForSeconds(esperaExtra);

        colisor.enabled = false;

        Parede parede = GetComponent<Parede>();
        if (parede != null) Destroy(parede);
    }

    bool TemTrigger(Animator a, string nome)
    {
        if (a == null || a.runtimeAnimatorController == null || string.IsNullOrEmpty(nome))
            return false;
        foreach (AnimatorControllerParameter p in a.parameters)
            if (p.name == nome) return true;
        return false;
    }

    void OnDrawGizmosSelected()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;
        Bounds zona = sr.bounds;
        zona.Expand(new Vector3(alcance * 2f, alcance * 2f, 0f));
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(zona.center, zona.size);
    }
}