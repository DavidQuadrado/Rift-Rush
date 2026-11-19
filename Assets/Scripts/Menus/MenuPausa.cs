using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de Pausa: Resume, Settings, Main Menu.
// Esc (ou P) abre e fecha. Enquanto está aberto o jogo fica parado (timeScale = 0).
public class MenuPausa : MonoBehaviour
{
    public static bool Pausado { get; private set; }

    [Tooltip("Tudo o que aparece quando o jogo está em pausa")]
    public GameObject raiz;
    public KeyCode teclaPausa = KeyCode.Escape;
    public KeyCode teclaPausa2 = KeyCode.P;
    public string cenaMenuPrincipal = "MainMenu";

    [Header("Botões")]
    public Button botaoResume;
    public Button botaoSettings;
    public Button botaoMainMenu;
    public Definicoes painelDefinicoes;

    [Header("Cartões da direita")]
    public TMP_Text textoBaterias;
    public TMP_Text textoTempo;
    public Image iconeSaltoDuplo;
    public TMP_Text nomeSaltoDuplo;
    public Image iconeDash;
    public TMP_Text nomeDash;
    public Sprite spriteSaltoDuplo;
    public Sprite spriteDash;
    public Sprite spriteBloqueada;
    public TMP_Text tituloExplicacao;
    public TMP_Text textoExplicacao;

    PlayerMovement jogador;

    void Awake()
    {
        Pausado = false;
        if (botaoResume != null) botaoResume.onClick.AddListener(Retomar);
        if (botaoSettings != null) botaoSettings.onClick.AddListener(AbrirDefinicoes);
        if (botaoMainMenu != null) botaoMainMenu.onClick.AddListener(IrParaMenuPrincipal);
    }

    void Start()
    {
        jogador = FindFirstObjectByType<PlayerMovement>();
        if (raiz != null) raiz.SetActive(false);
        if (painelDefinicoes != null) painelDefinicoes.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (Pausado) Time.timeScale = 1f;
        Pausado = false;
    }

    void Update()
    {
        bool definicoesAbertas = painelDefinicoes != null && painelDefinicoes.gameObject.activeSelf;
        if ((Input.GetKeyDown(teclaPausa) || Input.GetKeyDown(teclaPausa2)) && !definicoesAbertas && !MenuVitoria.Visivel
            && Definicoes.FrameFechado != Time.frameCount)
        {
            if (Pausado) Retomar();
            else Pausar();
        }

        if (Pausado)
        {
            AtualizarInfo();
            if (!definicoesAbertas && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null &&
                Input.GetAxisRaw("Vertical") != 0f)
                Selecionar(botaoResume);
        }
    }

    public void Pausar()
    {
        if (Pausado) return;
        Pausado = true;
        Time.timeScale = 0f;
        if (raiz != null) raiz.SetActive(true);
        if (jogador != null) jogador.enabled = false;   // não salta/anda enquanto escolhes no menu
        AtualizarInfo();
        Selecionar(botaoResume);
    }

    public void Retomar()
    {
        if (!Pausado) return;
        Pausado = false;
        Time.timeScale = 1f;
        if (painelDefinicoes != null) painelDefinicoes.gameObject.SetActive(false);
        if (raiz != null) raiz.SetActive(false);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        // reativa o jogador só no frame seguinte, para o Enter usado no menu não fazer um dash
        if (jogador != null) StartCoroutine(ReativarJogador());
    }

    IEnumerator ReativarJogador()
    {
        yield return null;
        if (jogador != null && !Pausado) jogador.enabled = true;
    }

    public void AbrirDefinicoes()
    {
        if (painelDefinicoes == null) return;
        painelDefinicoes.Abrir(() => Selecionar(botaoSettings));
    }

    public void IrParaMenuPrincipal()
    {
        Pausado = false;
        Time.timeScale = 1f;
        Checkpoint.existeCheckpointAtivo = false;
        SceneManager.LoadScene(cenaMenuPrincipal);
    }

    void AtualizarInfo()
    {
        if (textoBaterias != null)
            textoBaterias.text = EstatisticasNivel.BateriasApanhadas + "/" + EstatisticasNivel.TotalBaterias;
        if (textoTempo != null)
            textoTempo.text = EstatisticasNivel.TempoFormatado();

        bool salto = jogador != null && jogador.podeSaltoDuplo;
        bool dash = jogador != null && jogador.podeDash;
        if (iconeSaltoDuplo != null) iconeSaltoDuplo.sprite = salto ? spriteSaltoDuplo : spriteBloqueada;
        if (nomeSaltoDuplo != null) nomeSaltoDuplo.text = salto ? "Double Jump" : "???";
        if (iconeDash != null) iconeDash.sprite = dash ? spriteDash : spriteBloqueada;
        if (nomeDash != null) nomeDash.text = dash ? "Dash" : "???";

        // explicação da opção selecionada
        GameObject sel = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        string titulo = "RESUME", texto = "Go back to the game.";
        if (botaoSettings != null && sel == botaoSettings.gameObject)
        {
            titulo = "SETTINGS";
            texto = "Change the volume, turn the sound\non or off and switch fullscreen.";
        }
        else if (botaoMainMenu != null && sel == botaoMainMenu.gameObject)
        {
            titulo = "MAIN MENU";
            texto = "Leave the level and go back to the\ntitle screen. Progress will be lost.";
        }
        if (tituloExplicacao != null) tituloExplicacao.text = titulo;
        if (textoExplicacao != null) textoExplicacao.text = texto;
    }

    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(s.gameObject);
    }
}
