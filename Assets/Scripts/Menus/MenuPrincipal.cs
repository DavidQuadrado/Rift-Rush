// =====================================================================
//  SCRIPT MenuPrincipal
//  Menu Inicial: START, botão do som (canto superior direito) e engrenagem das definições.
//  O START abre o menu de níveis (MenuNiveis, criado por este script no Start).
//  Também troca a dica "PRESS ENTER TO START" para o botão do comando quando se usa comando.
// =====================================================================

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipal : MonoBehaviour
{
    // =========================== Controlar Variáveis dentro do Engine ===========================

    [Tooltip("Nome da cena que o START abre")]
    public string cenaDoJogo = "Nivel1";

    [Header("Botões")]
    public Button botaoStart;
    public Button botaoSom;
    public Button botaoDefinicoes;

    [Header("Som")]
    public Image imagemSom;
    public Sprite spriteSomLigado;
    public Sprite spriteSomDesligado;

    [Header("Definições")]
    public Definicoes painelDefinicoes;

    [Header("Dica (PRESS ENTER TO START)")]
    [Tooltip("Texto da dica. Se vazio, procura o objeto 'Dica'. Com o comando, 'ENTER' passa a ser a imagem do botão A / ✕")]
    public TMP_Text textoDica;
    [Tooltip("Palavra da dica que é trocada pelo botão do comando")]
    public string teclaNaDica = "ENTER";

    // =========================== Variáveis ===========================

    string dicaTeclado;
    MenuNiveis menuNiveis;   // menu de níveis (criado no Start)
    GameObject ultimoSelecionado;   // para tocar o som quando se muda para o Som / Definições

    // =========================== Eventos ===========================

    void Awake()
    {
        Time.timeScale = 1f;
        if (botaoStart != null) botaoStart.onClick.AddListener(Comecar);
        if (botaoSom != null) botaoSom.onClick.AddListener(AlternarSom);
        if (botaoDefinicoes != null) botaoDefinicoes.onClick.AddListener(AbrirDefinicoes);
        // Inscreve-se nos avisos: som mudou / dispositivo mudou / sprites dos botões mudaram
        Definicoes.AoMudarSom += AtualizarIconeSom;
        DispositivoAtual.AoMudar += AtualizarTeclas;
        TeclasUI.AoMudarSprites += AtualizarTeclas;
    }

    // Ao sair da cena cancela as inscrições (senão os avisos chamavam um objeto que já não existe)
    void OnDestroy()
    {
        Definicoes.AoMudarSom -= AtualizarIconeSom;
        DispositivoAtual.AoMudar -= AtualizarTeclas;
        TeclasUI.AoMudarSprites -= AtualizarTeclas;
    }

    void Start()
    {
        if (painelDefinicoes != null) painelDefinicoes.gameObject.SetActive(false);   // definições começam fechadas
        AtualizarIconeSom();
        LigarNavegacao();   // comando/setas também chegam aos botões do canto superior direito
        Selecionar(botaoStart);

        // Sem texto da dica no Inspector: procura um objeto de texto chamado "Dica"
        if (textoDica == null)
        {
            foreach (TMP_Text t in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "Dica") { textoDica = t; break; }
        }
        if (textoDica != null) dicaTeclado = textoDica.text;   // guarda o texto original (com "ENTER")
        AtualizarTeclas();

        // Menu de níveis: aparece quando se carrega em START
        menuNiveis = gameObject.AddComponent<MenuNiveis>();
        menuNiveis.Construir(botaoStart, textoDica);
        if (Niveis.AbrirMenuNiveis)   // veio de um nível (pausa / vitória): abre logo nos níveis
        {
            Niveis.AbrirMenuNiveis = false;
            menuNiveis.Abrir(false);
        }
    }

    // =========================== Funções ===========================

    // Troca a tecla da dica (e do rodapé, se existir) entre teclado e comando
    void AtualizarTeclas()
    {
        if (textoDica != null && dicaTeclado != null)
        {
            TeclasUI.Escrever(textoDica, DispositivoAtual.UsaComando
                ? dicaTeclado.Replace(teclaNaDica, TeclasUI.Botao("buttonSouth"))   // com comando: troca "ENTER" pela imagem do botão A / ✕
                : dicaTeclado);
        }
        TeclasUI.AtualizarRodape(transform.root);   // rodapé com as teclas (se existir)
    }

    void Update()
    {
        DestacarBotoesDoCanto();

        if (menuNiveis != null && menuNiveis.Aberto)
            return;   // o menu de níveis trata da seleção

        // Se nada estiver selecionado (ex.: clicou-se no vazio), as setas voltam a funcionar a partir do START
        bool definicoesAbertas = painelDefinicoes != null && painelDefinicoes.gameObject.activeSelf;
        if (!definicoesAbertas && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null &&
            Controls.ReadVector(Controls.NAVIGATE) != Vector2.zero)
            Selecionar(botaoStart);
    }

    // Botão START: abre o menu de níveis
    // (o código a seguir só corre se não houver menu de níveis: abre logo a cena do jogo)
    public void Comecar()
    {
        if (menuNiveis != null)
        {
            menuNiveis.Abrir();
            return;
        }

        Sons.TocarUI(Sons.MENU_START, 5);   // som de começar (prioridade 5)
        Checkpoint.existeCheckpointAtivo = false;   // começa do início, não de um checkpoint antigo
        Time.timeScale = 1f;
        SceneManager.LoadScene(cenaDoJogo);
    }

    // Botão do som: liga/desliga
    public void AlternarSom()
    {
        Definicoes.DefinirSom(!Definicoes.SomLigado);
    }

    // Engrenagem: abre o painel de definições; quando fechar, volta a selecionar a engrenagem
    public void AbrirDefinicoes()
    {
        if (painelDefinicoes == null) return;
        painelDefinicoes.Abrir(() => Selecionar(botaoDefinicoes));
    }

    // Ícone do altifalante conforme o som está ligado ou não
    void AtualizarIconeSom()
    {
        if (imagemSom != null)
            imagemSom.sprite = Definicoes.SomLigado ? spriteSomLigado : spriteSomDesligado;
    }

    // Seleciona um botão (para as setas/comando funcionarem a partir dele)
    // Botões do Som e das Definições: quando estão selecionados (comando / setas) ficam maiores,
    // para se ver bem onde está a seleção (a cor de seleção deles quase não se notava)
    void DestacarBotoesDoCanto()
    {
        GameObject sel = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;

        // som de mudar de opção ao entrar num destes botões
        if (sel != ultimoSelecionado && sel != null &&
            ((botaoSom != null && sel == botaoSom.gameObject) || (botaoDefinicoes != null && sel == botaoDefinicoes.gameObject)))
            Sons.TocarUI(Sons.MENU_MOVER, 0);
        ultimoSelecionado = sel;

        foreach (Button b in new[] { botaoSom, botaoDefinicoes })
        {
            if (b == null) continue;
            float alvo = sel == b.gameObject ? 1.3f : 1f;
            b.transform.localScale = Vector3.Lerp(b.transform.localScale, Vector3.one * alvo, Time.unscaledDeltaTime * 15f);
        }
    }

    // Liga os botões entre si para o comando e as setas do teclado:
    //   START  -> cima: Som
    //   Som    -> direita: Definições | baixo: START
    //   Definições -> esquerda: Som | baixo: START
    // (estavam em navegação "Explicit" sem ligações, por isso o comando não saía do START)
    void LigarNavegacao()
    {
        Selectable cima = botaoSom != null ? (Selectable)botaoSom : botaoDefinicoes;

        if (botaoStart != null)
        {
            Navigation n = botaoStart.navigation;
            n.mode = Navigation.Mode.Explicit;
            n.selectOnUp = cima;
            botaoStart.navigation = n;
        }
        if (botaoSom != null)
            botaoSom.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnRight = botaoDefinicoes,
                selectOnDown = botaoStart
            };
        if (botaoDefinicoes != null)
            botaoDefinicoes.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnLeft = botaoSom,
                selectOnDown = botaoStart
            };
    }

    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(s.gameObject);
    }
}
