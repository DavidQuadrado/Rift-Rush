using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de Pausa: Resume, Settings, Main Menu.
// Esc (ou P) abre e fecha. Enquanto está aberto o jogo fica parado (timeScale = 0).
public class MenuPausa : MonoBehaviour
{
    public static bool Pausado { get; private set; }

    [Tooltip("Tudo o que aparece quando o jogo está em pausa")]
    public GameObject raiz;
    [Tooltip("Ação do Input System que abre/fecha a pausa (Esc / P / Start)")]
    public string acaoPausa = Controls.PAUSE;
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

    [Header("Lista de teclas")]
    [Tooltip("Mostra um cartão CONTROLS com as teclas, por baixo das habilidades")]
    public bool mostrarControlos = true;
    [Tooltip("Espaço entre cartões (o mesmo que já existe entre os outros)")]
    public float espacoCartoes = 30f;
    [Tooltip("Tamanho máximo do texto das teclas (encolhe sozinho se não couber)")]
    public float tamanhoTextoTeclas = 26f;

    // Ações mostradas no cartão (título, ação do Input System)
    static readonly string[,] LISTA_TECLAS =
    {
        { "MOVE",     Controls.MOVE },
        { "JUMP",     Controls.JUMP },
        { "INTERACT", Controls.INTERACT },
        { "PAUSE",    Controls.PAUSE },
    };

    PlayerMovement jogador;
    TMP_Text teclasSaltoDuplo;   // criado no Start, por baixo do nome "Double Jump"
    TMP_Text teclasDash;         // criado no Start, por baixo do nome "Dash"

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
        CriarCartaoControlos();
        teclasSaltoDuplo = CriarTeclasHabilidade(nomeSaltoDuplo, "Teclas Salto Duplo", "Jump x2");
        teclasDash = CriarTeclasHabilidade(nomeDash, "Teclas Dash", TeclasDaAcao(Controls.DASH));
    }

    void OnDestroy()
    {
        if (Pausado) Time.timeScale = 1f;
        Pausado = false;
    }

    void Update()
    {
        bool definicoesAbertas = painelDefinicoes != null && painelDefinicoes.gameObject.activeSelf;
        if (Controls.WasPressed(acaoPausa) && !definicoesAbertas && !MenuVitoria.Visivel
            && Definicoes.FrameFechado != Time.frameCount)
        {
            if (Pausado) Retomar();
            else Pausar();
        }

        if (Pausado)
        {
            AtualizarInfo();
            if (!definicoesAbertas && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null &&
                Controls.ReadVector(Controls.NAVIGATE).y != 0f)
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

        bool salto = jogador != null && jogador.canDoubleJump;
        bool dash = jogador != null && jogador.canDash;
        if (iconeSaltoDuplo != null) iconeSaltoDuplo.sprite = salto ? spriteSaltoDuplo : spriteBloqueada;
        if (nomeSaltoDuplo != null) nomeSaltoDuplo.text = salto ? "Double Jump" : "???";
        if (iconeDash != null) iconeDash.sprite = dash ? spriteDash : spriteBloqueada;
        if (nomeDash != null) nomeDash.text = dash ? "Dash" : "???";
        // as teclas só aparecem quando a habilidade já está desbloqueada
        if (teclasSaltoDuplo != null) teclasSaltoDuplo.gameObject.SetActive(salto);
        if (teclasDash != null) teclasDash.gameObject.SetActive(dash);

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

    // ---------- Cartão CONTROLS (lista de teclas) ----------

    // Copia o cartão das habilidades (mesmo fundo e título), põe-no logo por baixo
    // e preenche-o com as teclas lidas das Input Actions.
    void CriarCartaoControlos()
    {
        if (!mostrarControlos || iconeDash == null || nomeDash == null)
            return;

        RectTransform habilidades = iconeDash.transform.parent as RectTransform;
        if (habilidades == null)
            return;

        RectTransform cartao = Instantiate(habilidades, habilidades.parent);
        cartao.name = "Cartao Controlos";
        cartao.SetSiblingIndex(habilidades.GetSiblingIndex() + 1);
        cartao.anchoredPosition = habilidades.anchoredPosition - new Vector2(0f, habilidades.sizeDelta.y + espacoCartoes);

        // Fica só o título; o resto (ícones e nomes das habilidades) sai
        TMP_Text titulo = null;
        foreach (Transform filho in cartao)
        {
            if (titulo == null && filho.name == "Titulo")
                titulo = filho.GetComponent<TMP_Text>();
            else
                Destroy(filho.gameObject);
        }
        if (titulo != null)
            titulo.text = "CONTROLS";

        // Cor do nome da ação = cor do título (mais escura); as teclas ficam claras
        string corRotulo = titulo != null ? ColorUtility.ToHtmlStringRGB(titulo.color) : "9AA3C7";

        // 2 colunas (as mesmas das habilidades)
        int linhasPorColuna = Mathf.CeilToInt(LISTA_TECLAS.GetLength(0) / 2f);
        const float yPrimeiraLinha = -78f;
        const float alturaLinha = 38f;
        float xColuna2 = 480f;
        float larguraColuna = Mathf.Max(200f, (cartao.sizeDelta.x - xColuna2) - 40f);

        int total = LISTA_TECLAS.GetLength(0);
        for (int i = 0; i < total; i++)
        {
            int coluna = i / linhasPorColuna;
            int linha = i % linhasPorColuna;

            TMP_Text t = Instantiate(nomeDash, cartao);
            t.name = "Teclas " + LISTA_TECLAS[i, 0];
            t.rectTransform.anchoredPosition = new Vector2(coluna == 0 ? 39f : xColuna2, yPrimeiraLinha - linha * alturaLinha);
            t.rectTransform.sizeDelta = new Vector2(larguraColuna, alturaLinha - 4f);
            t.enableAutoSizing = true;
            t.fontSizeMax = tamanhoTextoTeclas;
            t.fontSizeMin = 12f;
            t.richText = true;
            t.text = "<color=#" + corRotulo + ">" + LISTA_TECLAS[i, 0] + "</color>   " + TeclasDaAcao(LISTA_TECLAS[i, 1]);
        }

        float altura = -yPrimeiraLinha + linhasPorColuna * alturaLinha + 20f;
        cartao.sizeDelta = new Vector2(cartao.sizeDelta.x, altura);

        // Empurra para baixo os cartões que estavam por baixo das habilidades (ex.: explicação)
        float deslocamento = cartao.sizeDelta.y + espacoCartoes;
        foreach (Transform irmao in habilidades.parent)
        {
            RectTransform rt = irmao as RectTransform;
            if (rt == null || rt == cartao || rt == habilidades || !rt.name.StartsWith("Cartao"))
                continue;
            if (rt.anchoredPosition.y < habilidades.anchoredPosition.y)
                rt.anchoredPosition -= new Vector2(0f, deslocamento);
        }
    }

    // Texto pequeno por baixo do nome de uma habilidade, ex.: "Jump x2"
    TMP_Text CriarTeclasHabilidade(TMP_Text nomeHabilidade, string nomeObjeto, string texto)
    {
        if (!mostrarControlos || nomeHabilidade == null)
            return null;

        TMP_Text t = Instantiate(nomeHabilidade, nomeHabilidade.transform.parent);
        t.name = nomeObjeto;
        RectTransform rt = t.rectTransform;
        rt.anchoredPosition = nomeHabilidade.rectTransform.anchoredPosition - new Vector2(0f, nomeHabilidade.rectTransform.sizeDelta.y - 4f);
        rt.sizeDelta = new Vector2(Mathf.Max(nomeHabilidade.rectTransform.sizeDelta.x, 330f), 30f);
        t.enableAutoSizing = true;
        t.fontSizeMax = 20f;
        t.fontSizeMin = 12f;
        if (tituloExplicacao != null)
            t.color = tituloExplicacao.color;   // mesma cor (mais escura) dos títulos dos cartões
        t.text = texto;
        t.gameObject.SetActive(false);
        return t;
    }

    // Todas as teclas de teclado de uma ação, ex.: "Enter / L-Ctrl / K"
    static string TeclasDaAcao(string nomeAcao)
    {
        InputAction acao = Controls.GetAction(nomeAcao);
        if (acao == null)
            return "?";

        List<string> teclas = new List<string>();
        for (int i = 0; i < acao.bindings.Count; i++)
        {
            InputBinding b = acao.bindings[i];
            if (b.isComposite)
                continue;
            // O jogo é 2D de lado: no movimento só interessam esquerda/direita
            if (b.isPartOfComposite && (b.name == "up" || b.name == "down"))
                continue;
            if (!b.effectivePath.StartsWith("<Keyboard>"))
                continue;

            string nome = EncurtarTecla(InputControlPath.ToHumanReadableString(
                b.effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice));
            if (!teclas.Contains(nome))
                teclas.Add(nome);
        }

        return teclas.Count > 0 ? string.Join(" / ", teclas) : acao.GetBindingDisplayString();
    }

    static string EncurtarTecla(string nome)
    {
        switch (nome)
        {
            case "Left Arrow":    return "Left";
            case "Right Arrow":   return "Right";
            case "Up Arrow":      return "Up";
            case "Down Arrow":    return "Down";
            case "Left Control":  return "L-Ctrl";
            case "Right Control": return "R-Ctrl";
            case "Left Shift":    return "L-Shift";
            case "Right Shift":   return "R-Shift";
            case "Escape":        return "Esc";
            default:              return nome;
        }
    }

    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(s.gameObject);
    }
}
