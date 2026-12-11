// =====================================================================
//  SCRIPT MenuPausa
//  Menu de Pausa: Resume, Settings, Main Menu.
//  Esc (ou P / Start) abre e fecha. Enquanto está aberto o jogo fica parado (timeScale = 0).
//  À direita mostra cartões com: baterias e tempo, habilidades desbloqueadas (com as teclas),
//  a lista de teclas (CONTROLS, criada por código) e a explicação da opção selecionada.
//  As teclas trocam sozinhas para os botões do comando quando se joga com comando.
// =====================================================================

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPausa : MonoBehaviour
{
    // =========================== Variáveis ===========================

    // true enquanto o jogo está em pausa (outros scripts leem isto, ex.: Sons)
    public static bool Pausado { get; private set; }

    // =========================== Controlar Variáveis dentro do Engine ===========================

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
    static readonly string[,] LISTA_TECLAS =   // [linha, 0] = nome mostrado, [linha, 1] = ação
    {
        { "MOVE",     Controls.MOVE },
        { "JUMP",     Controls.JUMP },
        { "INTERACT", Controls.INTERACT },
        { "PAUSE",    Controls.PAUSE },
    };

    // =========================== Variáveis ===========================

    PlayerMovement jogador;
    TMP_Text teclasSaltoDuplo;   // criado no Start, por baixo do nome "Double Jump"
    TMP_Text teclasDash;         // criado no Start, por baixo do nome "Dash"

    // Linhas do cartão CONTROLS (para trocar entre teclado e comando)
    readonly List<TMP_Text> linhasTeclas = new List<TMP_Text>();
    readonly List<int> indicesTeclas = new List<int>();   // linha da LISTA_TECLAS de cada texto
    string corRotuloTeclas = "9AA3C7";   // cor do nome da ação (igual à do título)

    // =========================== Eventos ===========================

    // Inscreve-se nos avisos de troca de dispositivo/sprites para atualizar as teclas
    void OnEnable()  { DispositivoAtual.AoMudar += AtualizarTeclas; TeclasUI.AoMudarSprites += AtualizarTeclas; }
    void OnDisable() { DispositivoAtual.AoMudar -= AtualizarTeclas; TeclasUI.AoMudarSprites -= AtualizarTeclas; }

    void Awake()
    {
        Pausado = false;
        if (botaoResume != null) botaoResume.onClick.AddListener(Retomar);
        if (botaoSettings != null) botaoSettings.onClick.AddListener(AbrirDefinicoes);
        if (botaoMainMenu != null) botaoMainMenu.onClick.AddListener(IrParaMenuPrincipal);
    }

    // Começa tudo escondido e cria o cartão CONTROLS e as teclas por baixo das habilidades
    void Start()
    {
        jogador = FindFirstObjectByType<PlayerMovement>();
        if (raiz != null) raiz.SetActive(false);
        if (painelDefinicoes != null) painelDefinicoes.gameObject.SetActive(false);
        CriarCartaoControlos();
        teclasSaltoDuplo = CriarTeclasHabilidade(nomeSaltoDuplo, "Teclas Salto Duplo", "Jump x2");
        teclasDash = CriarTeclasHabilidade(nomeDash, "Teclas Dash", TeclasDaAcao(Controls.DASH));
        AtualizarTeclas();
    }

    // Ao sair da cena a meio da pausa, tira a pausa (senão o jogo ficava parado)
    void OnDestroy()
    {
        if (Pausado) Time.timeScale = 1f;
        Pausado = false;
    }

    void Update()
    {
        // Tecla de pausa: abre/fecha (não conta se as definições ou a vitória estiverem abertas,
        // nem no frame em que o Esc fechou as definições)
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

    // =========================== Funções ===========================

    // Abre a pausa
    public void Pausar()
    {
        if (Pausado) return;
        Pausado = true;
        Sons.TocarUI(Sons.PAUSA_ABRIR, 5);
        Time.timeScale = 0f;   // pára o jogo
        ModuloInputUI.Garantir();   // menus a funcionar com o comando
        if (raiz != null) raiz.SetActive(true);
        AtualizarTeclas();
        if (jogador != null) jogador.enabled = false;   // não salta/anda enquanto escolhes no menu
        AtualizarInfo();
        Selecionar(botaoResume);
    }

    // Resume: fecha a pausa e volta ao jogo
    public void Retomar()
    {
        if (!Pausado) return;
        Pausado = false;
        Sons.TocarUI(Sons.PAUSA_FECHAR, 5);
        Time.timeScale = 1f;
        if (painelDefinicoes != null) painelDefinicoes.gameObject.SetActive(false);
        if (raiz != null) raiz.SetActive(false);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);   // nenhum botão fica selecionado
        // reativa o jogador só no frame seguinte, para o Enter usado no menu não fazer um dash
        if (jogador != null) StartCoroutine(ReativarJogador());
    }

    // Coroutine: espera 1 frame e volta a ligar o jogador
    IEnumerator ReativarJogador()
    {
        yield return null;
        if (jogador != null && !Pausado) jogador.enabled = true;
    }

    // Settings: abre o painel; quando fechar, volta a selecionar o Settings
    public void AbrirDefinicoes()
    {
        if (painelDefinicoes == null) return;
        painelDefinicoes.Abrir(() => Selecionar(botaoSettings));
    }

    // Main Menu: tira a pausa e vai para o Menu Inicial (já no menu de níveis)
    public void IrParaMenuPrincipal()
    {
        Pausado = false;
        Time.timeScale = 1f;
        Checkpoint.existeCheckpointAtivo = false;
        Niveis.AbrirMenuNiveis = true;   // no Menu Inicial abre logo o menu de níveis
        SceneManager.LoadScene(cenaMenuPrincipal);
    }

    // Atualiza os cartões da direita (chamado em cada frame com a pausa aberta)
    void AtualizarInfo()
    {
        if (textoBaterias != null)
            textoBaterias.text = EstatisticasNivel.BateriasApanhadas + "/" + EstatisticasNivel.TotalBaterias;
        if (textoTempo != null)
            textoTempo.text = EstatisticasNivel.TempoFormatado();

        // Habilidades: ícone e nome se já foi apanhada; cadeado e "???" se ainda não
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
        string titulo = "RESUME", texto = "Go back to the game.";   // texto por defeito (Resume)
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

        // O cartão das habilidades é o pai do ícone do Dash
        RectTransform habilidades = iconeDash.transform.parent as RectTransform;
        if (habilidades == null)
            return;

        // Copia o cartão e põe-no logo por baixo
        RectTransform cartao = Instantiate(habilidades, habilidades.parent);
        cartao.name = "Cartao Controlos";
        cartao.SetSiblingIndex(habilidades.GetSiblingIndex() + 1);   // ordem na Hierarchy: logo a seguir às habilidades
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
        corRotuloTeclas = corRotulo;

        // 2 colunas (as mesmas das habilidades)
        // Posições das linhas de teclas (em píxeis do Canvas)
        int linhasPorColuna = Mathf.CeilToInt(LISTA_TECLAS.GetLength(0) / 2f);
        const float yPrimeiraLinha = -78f;
        const float alturaLinha = 38f;
        float xColuna2 = 480f;
        float larguraColuna = Mathf.Max(200f, (cartao.sizeDelta.x - xColuna2) - 40f);

        int total = LISTA_TECLAS.GetLength(0);
        for (int i = 0; i < total; i++)
        {
            // ex.: 4 ações em 2 colunas -> 0,1 na 1.ª coluna e 2,3 na 2.ª
            int coluna = i / linhasPorColuna;
            int linha = i % linhasPorColuna;

            // Cada linha é uma cópia do texto "Dash" (mesma fonte e estilo)
            TMP_Text t = Instantiate(nomeDash, cartao);
            t.name = "Teclas " + LISTA_TECLAS[i, 0];
            t.rectTransform.anchoredPosition = new Vector2(coluna == 0 ? 39f : xColuna2, yPrimeiraLinha - linha * alturaLinha);
            t.rectTransform.sizeDelta = new Vector2(larguraColuna, alturaLinha - 4f);
            t.enableAutoSizing = true;
            t.fontSizeMax = tamanhoTextoTeclas;
            t.fontSizeMin = 12f;
            t.richText = true;
            t.text = "<color=#" + corRotulo + ">" + LISTA_TECLAS[i, 0] + "</color>   " + TeclasDaAcao(LISTA_TECLAS[i, 1]);
            linhasTeclas.Add(t);
            indicesTeclas.Add(i);
        }

        // Altura do cartão conforme o número de linhas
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

        // Cópia do nome da habilidade, um pouco mais abaixo e mais pequena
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

    // ---------- Teclado <-> Comando ----------

    // Reescreve as teclas do cartão CONTROLS, do Dash e do rodapé
    // conforme o jogador esteja a usar o teclado ou o comando.
    void AtualizarTeclas()
    {
        // Linhas do cartão CONTROLS
        for (int k = 0; k < linhasTeclas.Count; k++)
        {
            if (linhasTeclas[k] == null) continue;
            int i = indicesTeclas[k];
            TeclasUI.Escrever(linhasTeclas[k], "<color=#" + corRotuloTeclas + ">" + LISTA_TECLAS[i, 0] + "</color>   " + TeclasDaAcao(LISTA_TECLAS[i, 1]));
        }
        if (teclasDash != null)
        {
            TeclasUI.Escrever(teclasDash, TeclasDaAcao(Controls.DASH));
        }

        TeclasUI.AtualizarRodape(raiz != null ? raiz.transform : transform);
    }

    // Botões do comando de uma ação, ex.: "A" (Xbox), "CROSS" (PlayStation)
    static string BotoesDoComando(InputAction acao)
    {
        // Percorre os botões ligados à ação e fica só com os do comando (sem repetidos)
        List<string> botoes = new List<string>();
        for (int i = 0; i < acao.bindings.Count; i++)
        {
            InputBinding b = acao.bindings[i];
            if (b.isComposite) continue;   // o "grupo" (ex.: WASD) não é uma tecla, só as partes
            if (b.isPartOfComposite && (b.name == "up" || b.name == "down")) continue;
            string caminho = b.effectivePath;
            if (string.IsNullOrEmpty(caminho) || !caminho.StartsWith("<Gamepad>/")) continue;

            string nome = TeclasUI.Botao(caminho.Substring("<Gamepad>/".Length));
            if (!botoes.Contains(nome))
                botoes.Add(nome);
        }
        return botoes.Count > 0 ? string.Join(" / ", botoes) : "-";   // junta com " / " (ex.: "A / B")
    }

    // Todas as teclas de uma ação, ex.: "Enter / L-Ctrl / K" (ou os botões do comando, se estiver a ser usado)
    static string TeclasDaAcao(string nomeAcao)
    {
        InputAction acao = Controls.GetAction(nomeAcao);
        if (acao == null)
            return "?";
        if (DispositivoAtual.UsaComando)
            return BotoesDoComando(acao);

        // Teclado: percorre as teclas ligadas à ação (sem repetidos)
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
                b.effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice));   // ex.: "<Keyboard>/leftCtrl" -> "Left Control"
            if (!teclas.Contains(nome))
                teclas.Add(nome);
        }

        return teclas.Count > 0 ? string.Join(" / ", teclas) : acao.GetBindingDisplayString();
    }

    // Nomes mais curtos para caberem no cartão (ex.: "Left Control" -> "L-Ctrl")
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

    // Seleciona um botão (para as setas/comando funcionarem a partir dele)
    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(s.gameObject);
    }
}
