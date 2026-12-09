using System.Collections;
using UnityEngine;

// Põe este script num portão ou alçapão (objeto com SpriteRenderer + BoxCollider2D).
// 1) Começa FECHADO: é sólido e o jogador não passa.
// 2) Quando o jogador está perto aparece a tecla E.
// 3) Ao carregar em E gasta baterias (por defeito 2). Se tiver que chegue, o portão ABRE:
//    troca para a sprite aberta e deixa de ser sólido, por isso o jogador passa
//    (num alçapão no chão, o jogador cai pelo buraco).
// 4) Só abre se o checkpoint anterior ao portão já estiver ativado.
// 5) Se faltar alguma coisa, aparece uma mensagem a dizer o que falta
//    (baterias e/ou "Need Activate CheckPoint!").
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class Portao : MonoBehaviour
{
    [Header("Sprites")]
    [Tooltip("Sprite do portão fechado (se vazio, usa a que já está no objeto)")]
    public Sprite spriteFechado;
    [Tooltip("Sprite do portão aberto")]
    public Sprite spriteAberto;

    [Header("Interação")]
    [Tooltip("Ação do Input System usada para abrir (E / Button North)")]
    public string acaoAbrir = Controls.INTERACT;
    [Tooltip("Quantas baterias custa abrir")]
    public int custoBaterias = 2;
    [Tooltip("Distância à volta do portão a que o jogador já pode carregar em E")]
    public float alcance = 1f;

    [Header("Checkpoint")]
    [Tooltip("Ligado = o portão só abre depois de ativar o checkpoint anterior")]
    public bool precisaCheckpoint = true;
    [Tooltip("Checkpoint que tem de estar ativo. Vazio = usa o checkpoint mais próximo à esquerda do portão.")]
    public Checkpoint checkpointAnterior;

    [Header("Aviso da tecla E")]
    [Tooltip("Arrasta para aqui a imagem TeclaE. O script cria o aviso automaticamente.")]
    public Sprite spriteTecla;
    [Tooltip("(Opcional) Reserva: só aparece se não houver sprite para este botão nos caminhos de TeclasUI.cs")]
    public Sprite spriteComando;
    [Tooltip("Tamanho da tecla no jogo")]
    public float tamanhoTecla = 4f;
    [Tooltip("Distância da tecla acima do topo do portão")]
    public float alturaAviso = 0.3f;
    [Tooltip("Order in Layer da tecla (mais alto = mais à frente)")]
    public int ordemTecla = 20;

    [Header("Colisão")]
    [Tooltip("Ligado = o tamanho do collider acompanha o desenho do portão fechado")]
    public bool ajustarColisor = true;
    [Tooltip("Ligado = fechado conta como chão (o jogador pode estar em cima, ex.: alçapão). Usa a tag Ground.")]
    public bool contaComoChao = true;
    [Tooltip("Ligado = enquanto está fechado, os robôs (Trator) dão a volta quando chegam ao portão")]
    public bool robosDaoVolta = true;

    public enum QuandoRetirarColisao { DepoisDeXSegundos, NoFimDaAnimacao }

    [Header("Quando o jogador pode passar")]
    [Tooltip("DepoisDeXSegundos = tu escolhes o tempo em 'Tempo Retirar Colisao'.\nNoFimDaAnimacao = espera que a animação de abrir acabe (+ 'Espera Extra').")]
    public QuandoRetirarColisao retirarColisao = QuandoRetirarColisao.DepoisDeXSegundos;
    [Tooltip("Segundos desde que carregas em E até o portão deixar de ser sólido (modo DepoisDeXSegundos)")]
    [Min(0f)] public float tempoRetirarColisao = 1f;
    [Tooltip("Segundos extra depois da animação acabar (modo NoFimDaAnimacao)")]
    [Min(0f)] public float esperaExtra = 0f;

    [Header("Animator (opcional)")]
    [Tooltip("Se o objeto tiver um Animator com este trigger, é ele que faz a animação de abrir")]
    public string triggerAbrir = "Abrir";

    [Header("Som (opcional)")]
    public AudioClip somAbrir;
    [Range(0f, 1f)] public float volume = 1f;

    [Header("Debug")]
    public bool mostrarMensagens = false;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D colisor;
    private Animator animator;
    private GameObject avisoTecla;
    private PlayerMovement jogador;
    private Collider2D colisorJogador;
    private bool jogadorPerto = false;
    private bool aberto = false;

    public bool EstaAberto => aberto;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        colisor = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        // Começa FECHADO
        if (spriteFechado == null)
            spriteFechado = spriteRenderer.sprite;
        else
            spriteRenderer.sprite = spriteFechado;

        if (spriteAberto == null && !TemTrigger(animator, triggerAbrir))
            Debug.LogWarning("[Portao] Falta a 'Sprite Aberto' no Inspector!", this);

        // Fechado = sólido
        colisor.isTrigger = false;
        colisor.enabled = true;
        if (ajustarColisor && spriteFechado != null)
        {
            colisor.offset = spriteFechado.bounds.center;
            colisor.size = spriteFechado.bounds.size;
        }
        if (contaComoChao && gameObject.CompareTag("Untagged"))
            gameObject.tag = "Ground";
        if (robosDaoVolta && GetComponent<Parede>() == null)
            gameObject.AddComponent<Parede>();

        // Jogador
        GameObject go = GameObject.FindGameObjectWithTag("Player");
        if (go != null)
        {
            jogador = go.GetComponent<PlayerMovement>();
            colisorJogador = go.GetComponent<Collider2D>();
        }
        else
        {
            Debug.LogWarning("[Portao] Não encontrei nenhum objeto com a Tag 'Player'!", this);
        }

        if (precisaCheckpoint && checkpointAnterior == null)
            checkpointAnterior = ProcurarCheckpointAnterior();

        CriarAviso();
    }

    // O checkpoint mais próximo que está antes (à esquerda) do portão; se não houver, o mais próximo de todos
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
        Checkpoint escolhido = melhor != null ? melhor : maisPerto;
        if (escolhido == null)
            Debug.LogWarning("[Portao] 'Precisa Checkpoint' está ligado mas não há nenhum checkpoint no nível: o portão abre só com baterias.", this);
        else if (mostrarMensagens)
            Debug.Log("[Portao] Checkpoint anterior: " + escolhido.name, this);
        return escolhido;
    }

    void CriarAviso()
    {
        if (spriteTecla == null)
        {
            Debug.LogWarning("[Portao] Arrasta a imagem TeclaE para o campo 'Sprite Tecla' para aparecer o aviso.", this);
            return;
        }
        avisoTecla = new GameObject("AvisoTecla");
        avisoTecla.transform.SetParent(transform);
        SpriteRenderer sr = avisoTecla.AddComponent<SpriteRenderer>();
        sr.sprite = spriteTecla;
        // Troca para o botão do comando quando se joga com gamepad
        avisoTecla.AddComponent<IconeInteracao>().Configurar(spriteTecla, spriteComando, acaoAbrir);
        sr.sortingLayerID = spriteRenderer.sortingLayerID;
        sr.sortingOrder = ordemTecla;

        // Mantém o mesmo tamanho, seja qual for a escala do portão
        float escalaPai = Mathf.Abs(transform.lossyScale.x);
        if (escalaPai > 0f)
            avisoTecla.transform.localScale = Vector3.one * (tamanhoTecla / escalaPai);

        // Centrada, logo acima do topo do portão
        Bounds b = spriteRenderer.bounds;
        avisoTecla.transform.position = new Vector3(b.center.x, b.max.y + alturaAviso, transform.position.z);
        avisoTecla.SetActive(false);
    }

    void Update()
    {
        if (aberto) return;

        // O portão é sólido, por isso em vez de um trigger usamos uma zona à volta dele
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
            if (avisoTecla != null) avisoTecla.SetActive(perto);
            if (mostrarMensagens && perto)
                Debug.Log("[Portao] Jogador perto. Carrega em " + Controls.KeyName(acaoAbrir) + " para abrir.");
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
                    // diz o que falta: baterias e/ou o checkpoint (numa linha por baixo)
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

    public void Abrir()
    {
        if (aberto) return;
        aberto = true;
        Sons.Tocar(Sons.PORTAO_ABRIR);

        if (TemTrigger(animator, triggerAbrir))
            animator.SetTrigger(triggerAbrir);
        else if (spriteAberto != null)
            spriteRenderer.sprite = spriteAberto;

        // Só deixa de ser sólido quando a animação de abrir acabar
        StartCoroutine(DesativarDepoisDaAnimacao());

        if (avisoTecla != null) avisoTecla.SetActive(false);
        if (somAbrir != null)
            AudioSource.PlayClipAtPoint(somAbrir, transform.position, volume);

        if (mostrarMensagens)
            Debug.Log("[Portao] Aberto.", this);
    }

    IEnumerator DesativarDepoisDaAnimacao()
    {
        if (retirarColisao == QuandoRetirarColisao.DepoisDeXSegundos)
        {
            // Tempo escolhido no Inspector, contado a partir do momento em que carregas em E
            if (tempoRetirarColisao > 0f)
                yield return new WaitForSeconds(tempoRetirarColisao);
        }
        else if (TemTrigger(animator, triggerAbrir))
        {
            int estadoInicial = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
            float limite = Time.time + 10f;   // segurança: nunca espera mais de 10 s
            yield return null;

            // espera que o Animator passe para o estado de abrir
            while (Time.time < limite &&
                   (animator.IsInTransition(0) || animator.GetCurrentAnimatorStateInfo(0).fullPathHash == estadoInicial))
                yield return null;

            // espera que a animação de abrir chegue ao fim
            while (Time.time < limite && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
                yield return null;
        }

        if (retirarColisao == QuandoRetirarColisao.NoFimDaAnimacao && esperaExtra > 0f)
            yield return new WaitForSeconds(esperaExtra);

        // Deixa de ser sólido: o jogador passa (ou cai, se for um alçapão)
        colisor.enabled = false;

        // Os robôs também já podem passar
        Parede parede = GetComponent<Parede>();
        if (parede != null) Destroy(parede);

        if (mostrarMensagens)
            Debug.Log("[Portao] Já se pode passar.", this);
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

    // Mostra a zona onde o jogador pode carregar em E (janela Scene)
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
