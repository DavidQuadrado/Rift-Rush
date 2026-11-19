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

    void Awake()
    {
        Time.timeScale = 1f;
        if (botaoStart != null) botaoStart.onClick.AddListener(Comecar);
        if (botaoSom != null) botaoSom.onClick.AddListener(AlternarSom);
        if (botaoDefinicoes != null) botaoDefinicoes.onClick.AddListener(AbrirDefinicoes);
        Definicoes.AoMudarSom += AtualizarIconeSom;
    }

    void OnDestroy()
    {
        Definicoes.AoMudarSom -= AtualizarIconeSom;
    }

    void Start()
    {
        if (painelDefinicoes != null) painelDefinicoes.gameObject.SetActive(false);
        AtualizarIconeSom();
        Selecionar(botaoStart);
    }

    void Update()
    {
        // Se nada estiver selecionado (ex.: clicou-se no vazio), as setas voltam a funcionar a partir do START
        bool definicoesAbertas = painelDefinicoes != null && painelDefinicoes.gameObject.activeSelf;
        if (!definicoesAbertas && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null &&
            (Input.GetAxisRaw("Vertical") != 0f || Input.GetAxisRaw("Horizontal") != 0f))
            Selecionar(botaoStart);
    }

    public void Comecar()
    {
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
