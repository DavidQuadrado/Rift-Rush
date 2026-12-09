using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu Inicial: START, botão do som (canto superior direito) e engrenagem das definições.
public class MenuPrincipal : MonoBehaviour
{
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

    string dicaTeclado;
    MenuNiveis menuNiveis;   // menu de níveis (criado no Start)

    void Awake()
    {
        Time.timeScale = 1f;
        if (botaoStart != null) botaoStart.onClick.AddListener(Comecar);
        if (botaoSom != null) botaoSom.onClick.AddListener(AlternarSom);
        if (botaoDefinicoes != null) botaoDefinicoes.onClick.AddListener(AbrirDefinicoes);
        Definicoes.AoMudarSom += AtualizarIconeSom;
        DispositivoAtual.AoMudar += AtualizarTeclas;
        TeclasUI.AoMudarSprites += AtualizarTeclas;
    }

    void OnDestroy()
    {
        Definicoes.AoMudarSom -= AtualizarIconeSom;
        DispositivoAtual.AoMudar -= AtualizarTeclas;
        TeclasUI.AoMudarSprites -= AtualizarTeclas;
    }

    void Start()
    {
        if (painelDefinicoes != null) painelDefinicoes.gameObject.SetActive(false);
        AtualizarIconeSom();
        Selecionar(botaoStart);

        if (textoDica == null)
        {
            foreach (TMP_Text t in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t.name == "Dica") { textoDica = t; break; }
        }
        if (textoDica != null) dicaTeclado = textoDica.text;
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

    // Troca a tecla da dica (e do rodapé, se existir) entre teclado e comando
    void AtualizarTeclas()
    {
        if (textoDica != null && dicaTeclado != null)
        {
            TeclasUI.Escrever(textoDica, DispositivoAtual.UsaComando
                ? dicaTeclado.Replace(teclaNaDica, TeclasUI.Botao("buttonSouth"))
                : dicaTeclado);
        }
        TeclasUI.AtualizarRodape(transform.root);
    }

    void Update()
    {
        if (menuNiveis != null && menuNiveis.Aberto)
            return;   // o menu de níveis trata da seleção

        // Se nada estiver selecionado (ex.: clicou-se no vazio), as setas voltam a funcionar a partir do START
        bool definicoesAbertas = painelDefinicoes != null && painelDefinicoes.gameObject.activeSelf;
        if (!definicoesAbertas && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null &&
            Controls.ReadVector(Controls.NAVIGATE) != Vector2.zero)
            Selecionar(botaoStart);
    }

    public void Comecar()
    {
        if (menuNiveis != null)
        {
            menuNiveis.Abrir();
            return;
        }

        Sons.TocarUI(Sons.MENU_START, 5);
        Checkpoint.existeCheckpointAtivo = false;   // começa do início, não de um checkpoint antigo
        Time.timeScale = 1f;
        SceneManager.LoadScene(cenaDoJogo);
    }

    public void AlternarSom()
    {
        Definicoes.DefinirSom(!Definicoes.SomLigado);
    }

    public void AbrirDefinicoes()
    {
        if (painelDefinicoes == null) return;
        painelDefinicoes.Abrir(() => Selecionar(botaoDefinicoes));
    }

    void AtualizarIconeSom()
    {
        if (imagemSom != null)
            imagemSom.sprite = Definicoes.SomLigado ? spriteSomLigado : spriteSomDesligado;
    }

    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(s.gameObject);
    }
}
