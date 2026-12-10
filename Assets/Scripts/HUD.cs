// =====================================================================
//  SCRIPT HUD
// =====================================================================

using TMPro;            
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    const string PASTA = "Assets/Sprites/UI/";
    public const string PAINEL          = PASTA + "painel_9slice_48x24.png";
    public const string SEPARADOR       = PASTA + "separador_3x18.png";
    public const string SLOT_ATIVO      = PASTA + "slot_habilidade_ativo_22x22.png";
    public const string SLOT_NORMAL     = PASTA + "slot_habilidade_normal_22x22.png";
    public const string SLOT_BLOQUEADO  = PASTA + "slot_habilidade_bloqueado_22x22.png";
    // ícones das habilidades (Assets/Sprites): ligado = pronta a usar, desligado = em espera
    public const string ICONE_SALTO_LIGADO    = "Assets/Sprites/icone_duplo_salto_ligado_16x16.png";
    public const string ICONE_SALTO_DESLIGADO = "Assets/Sprites/icone_duplo_salto_desligado_16x16.png";
    public const string ICONE_DASH_LIGADO     = "Assets/Sprites/icone_dash_ligado_16x16.png";
    public const string ICONE_DASH_DESLIGADO  = "Assets/Sprites/icone_dash_desligado_16x16.png";
    public const string ICONE_BLOQUEADO = "Assets/Sprites/icone_bloqueado_16x16.png";
    public const string BATERIA_JOGO    = "Assets/Sprites/Bateria.png#Icon10_35_0";
    public const string VIDA_CHEIA      = PASTA + "vida_cheia_12x12.png";
    public const string VIDA_VAZIA      = PASTA + "vida_vazia_12x12.png";
    public const string VIDA_PERDER     = PASTA + "vida_perder_12x12_4frames.png";
    public static string[] TodosCaminhos()
    {
        return new[] { PAINEL, SEPARADOR, SLOT_ATIVO, SLOT_NORMAL, SLOT_BLOQUEADO, ICONE_SALTO_LIGADO, ICONE_SALTO_DESLIGADO,
                       ICONE_DASH_LIGADO, ICONE_DASH_DESLIGADO, ICONE_BLOQUEADO, BATERIA_JOGO,
                       VIDA_CHEIA, VIDA_VAZIA, VIDA_PERDER };
    }


    [Header("Jogador")]
    [Tooltip("Se ficar vazio, procura o objeto com a Tag 'Player'")]
    public PlayerMovement jogador;
    [Tooltip("Sprite da bateria")]
    public Sprite spriteBateria;

    [Header("Barra")]
    [Tooltip("Quantas vezes a barra nativa (168x30 px) é aumentada, num ecrã de 1920x1080. 4 = 672x120.")]
    public int escala = 4;
    [Tooltip("Posição da barra (ecrã de referência 1920x1080).\nX = desvio do centro (positivo = direita, negativo = esquerda).\nY = distância ao FUNDO do ecrã.\nPode ser mudada durante o Play.")]
    public Vector2 posicaoBarra = new Vector2(0f, 140f);
    [Tooltip("Duração de cada frame da animação de perder uma vida (segundos)")]
    public float duracaoFramePerderVida = 0.08f;
    [Tooltip("Brilho verde à volta das vidas cheias")]
    public Color corBrilhoVida = new Color32(57, 255, 143, 255);
    [Range(0f, 1f)] public float intensidadeBrilhoVida = 0.45f;
    [Tooltip("Efeito de 'pop' quando a habilidade é desbloqueada")]
    public bool efeitoAoDesbloquear = true;

    [Header("Texto (números da barra e mensagens)")]
    [Tooltip("Fonte usada no número das baterias, nos segundos do dash e nas mensagens")]
    public TMP_FontAsset fonte;
    [Tooltip("Número das baterias em dois tons, com as cores dos dígitos da barra (branco-lilás em cima, ciano-claro em baixo)")]
    public Color corTextoTopo = new Color32(242, 236, 255, 255);
    public Color corTextoBase = new Color32(184, 250, 255, 255);
    [Tooltip("Tamanho do número das baterias (com a fonte pixel usa múltiplos de 10)")]
    public float tamanhoTextoBaterias = 50f;
    [Tooltip("Tamanho do 'x' em relação ao número (1 = igual)")]
    [Range(0.3f, 1f)] public float tamanhoDoX = 0.8f;
    [Tooltip("Espaço entre o 'x' e o número (em 'em': 0.1 = 10% da largura de uma letra)")]
    [Range(0f, 1f)] public float espacoEntreXeNumero = 0.1f;
    [Tooltip("Largura fixa de cada algarismo (em 'em'), para o número não mudar de sítio quando o valor muda")]
    [Range(0.3f, 1.2f)] public float larguraAlgarismo = 0.75f;

    [Header("Mensagens (caixa néon, igual aos menus)")]
    [Tooltip("Posição das mensagens amarelas (ecrã de referência 1920x1080).\nX = desvio do centro (positivo = direita, negativo = esquerda).\nY = distância ao TOPO do ecrã.\nPode ser mudada durante o Play.")]
    public Vector2 posicaoMensagem = new Vector2(0f, 30f);
    public Color corMensagem = new Color(1f, 0.8235294f, 0.24705882f, 1f);
    [Tooltip("Cor da borda da caixa das mensagens")]
    public Color corBordaMensagem = new Color(0f, 0.9f, 1f, 1f);
    [Tooltip("Tamanho do texto das mensagens (com a fonte pixel usa múltiplos de 10)")]
    public float tamanhoMensagem = 40f;
    [Tooltip("Espaço entre o texto e a borda da caixa")]
    public float margemMensagem = 26f;

    // =========================== Variáveis ===========================

    const int LARGURA_BARRA = 168, ALTURA_BARRA = 30;
    const int SLOT1_X = 5, SLOT2_X = 30, SLOT_Y = 4, SLOT_T = 22;
    const int SEPARADOR1_X = 55, SEPARADOR2_X = 103, SEPARADOR_Y = 6;
    const int BATERIA_X = 61, BATERIA_Y = 7, BATERIA_L = 14, BATERIA_A = 16;
    const int NUMERO_X = 78, NUMERO_Y = 5, NUMERO_A = 20;   // "x N" logo a seguir à bateria
    const int VIDA_X = 112, VIDA_Y = 9, VIDA_PASSO = 16, VIDA_T = 12;

    // Sprites 
    Sprite sSlotAtivo, sSlotNormal, sSlotBloqueado, sBloqueado, sVidaCheia, sVidaVazia;
    Sprite[] sPerderVida;
    RectTransform barra;
    TextMeshProUGUI numeroBaterias;
    int ultimasBaterias = -1;
    Habilidade salto, dash;
    Vida[] vidas;
    TextMeshProUGUI textoMensagem;
    RectTransform caixaMensagem;
    CanvasGroup grupoMensagem;
    string ultimaMensagem = "";
    float popMensagemAte;


    bool tinhaDash, tinhaSaltoDuplo, primeiraVez = true;
    int ultimaVida = -1;

    class Habilidade
    {
        public RectTransform raiz;
        public Image slot;
        public Image ligado;
        public Image desligado;
        public Image enche;
        public Image bloqueado;
        public TextMeshProUGUI segundos;
        public float popAte;
    }

    // Peças de uma vida
    class Vida
    {
        public Image cheia;
        public Image brilho;
        public Image outra;
        public float perdeuEm = -1f;
    }

    // =========================== Eventos ===========================

    void Start()
    {
        if (jogador == null)
        {
            GameObject go = GameObject.FindGameObjectWithTag("Player");
            if (go != null)
                jogador = go.GetComponent<PlayerMovement>();
        }
        if (jogador == null)
        {
            Debug.LogWarning("[HUD] Não encontrei o jogador (Tag 'Player')!", this);
            enabled = false;
            return;
        }

        sSlotAtivo = CarregarSprite(SLOT_ATIVO);
        sSlotNormal = CarregarSprite(SLOT_NORMAL);
        sSlotBloqueado = CarregarSprite(SLOT_BLOQUEADO);
        sBloqueado = CarregarSprite(ICONE_BLOQUEADO);
        sVidaCheia = CarregarSprite(VIDA_CHEIA);
        sVidaVazia = CarregarSprite(VIDA_VAZIA);
        if (spriteBateria == null) spriteBateria = CarregarSprite(BATERIA_JOGO);
        sPerderVida = Cortar(CarregarSprite(VIDA_PERDER), VIDA_T);

        CriarInterface();
    }

    void Update()
    {
        barra.anchoredPosition = posicaoBarra;
        caixaMensagem.anchoredPosition = new Vector2(posicaoMensagem.x, -posicaoMensagem.y);

        // Número de baterias no Inventário 

        if (jogador.batteries != ultimasBaterias)
        {
            ultimasBaterias = jogador.batteries;
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            float subir = 0.35f * (1f - tamanhoDoX);   
            numeroBaterias.enableAutoSizing = ultimasBaterias >= 10;
            if (!numeroBaterias.enableAutoSizing) numeroBaterias.fontSize = numeroBaterias.fontSizeMax;
            numeroBaterias.text = "<size=" + Mathf.RoundToInt(tamanhoDoX * 100f) + "%><voffset=" + subir.ToString("0.###", ci) + "em>x</voffset></size>"
                                + "<space=" + espacoEntreXeNumero.ToString("0.###", ci) + "em>"
                                + "<mspace=" + larguraAlgarismo.ToString("0.###", ci) + "em>" + ultimasBaterias + "</mspace>";
        }

        // Vidas
        if (ultimaVida != -1 && jogador.health < ultimaVida)
            for (int i = jogador.health; i < ultimaVida && i < vidas.Length; i++)
                vidas[i].perdeuEm = Time.time;
        if (ultimaVida != -1 && jogador.health > ultimaVida)
            for (int i = ultimaVida; i < jogador.health && i < vidas.Length; i++)
                vidas[i].perdeuEm = -1f;
        ultimaVida = jogador.health;

        float pulso = 0.75f + 0.25f * Mathf.Sin(Time.time * 4f);
        for (int i = 0; i < vidas.Length; i++)
        {
            Vida v = vidas[i];
            bool cheia = i < jogador.health;
            v.cheia.enabled = cheia;
            v.brilho.enabled = cheia;
            v.brilho.color = new Color(1f, 1f, 1f, pulso);
            v.outra.enabled = !cheia;
            if (cheia) continue;

            int frame = v.perdeuEm < 0f ? int.MaxValue : Mathf.FloorToInt((Time.time - v.perdeuEm) / duracaoFramePerderVida);
            v.outra.sprite = frame < sPerderVida.Length ? sPerderVida[frame] : sVidaVazia;
        }

        bool temDash = jogador.canDash;
        bool temSaltoDuplo = jogador.canDoubleJump;
        if (!primeiraVez && efeitoAoDesbloquear)
        {
            if (temDash && !tinhaDash) dash.popAte = Time.time + 0.4f;
            if (temSaltoDuplo && !tinhaSaltoDuplo) salto.popAte = Time.time + 0.4f;
        }
        tinhaDash = temDash;
        tinhaSaltoDuplo = temSaltoDuplo;
        primeiraVez = false;

        // Mostra o DoubleJump
        if (!temSaltoDuplo) MostrarBloqueada(salto);
        else MostrarHabilidade(salto, jogador.DoubleJumpAvailable ? 1f : 0f, 0);
        Pop(salto);

        // Mostrar Dash
        if (!temDash) MostrarBloqueada(dash);
        else
        {
            float frac = jogador.DashCooldownFraction;
            MostrarHabilidade(dash, 1f - frac, frac > 0f ? Mathf.CeilToInt(jogador.DashSecondsRemaining) : 0);
        }
        Pop(dash);

        string msg = jogador.CurrentMessage;

        if (msg != "" && msg != ultimaMensagem)
        {
            textoMensagem.text = msg;
            textoMensagem.ForceMeshUpdate();
            float largura = Mathf.Max(220f, textoMensagem.preferredWidth + margemMensagem * 2f);
            float altura = Mathf.Max(tamanhoMensagem, textoMensagem.preferredHeight);
            caixaMensagem.sizeDelta = new Vector2(largura, altura + margemMensagem * 1.4f);
            popMensagemAte = Time.unscaledTime + 0.12f;
        }

        ultimaMensagem = msg;

        grupoMensagem.alpha = Mathf.MoveTowards(grupoMensagem.alpha, msg != "" ? 1f : 0f, Time.unscaledDeltaTime * 8f);
        float escalaMsg = Time.unscaledTime < popMensagemAte ? 1.08f : 1f;
        caixaMensagem.localScale = Vector3.Lerp(caixaMensagem.localScale, Vector3.one * escalaMsg, Time.unscaledDeltaTime * 20f);
    }

    // =========================== Funções ===========================

    void MostrarHabilidade(Habilidade h, float enchimento, int segundos)
    {
        bool pronta = enchimento >= 1f;
        h.slot.sprite = pronta ? sSlotAtivo : sSlotNormal;
        h.bloqueado.enabled = false;
        h.ligado.enabled = pronta;
        h.desligado.enabled = !pronta;
        h.enche.enabled = !pronta && enchimento > 0f;
        h.enche.fillAmount = enchimento;
        if (h.segundos != null) h.segundos.text = segundos > 0 ? segundos.ToString() : "";
    }

    // Habilidades Bloqueadas
    void MostrarBloqueada(Habilidade h)
    {
        h.slot.sprite = sSlotBloqueado;
        h.bloqueado.enabled = true;
        h.ligado.enabled = h.desligado.enabled = h.enche.enabled = false;
        if (h.segundos != null) h.segundos.text = "";
    }

    static void Pop(Habilidade h)
    {
        float resta = h.popAte - Time.time;
        float e = resta > 0f ? 1f + Mathf.Sin((1f - resta / 0.4f) * Mathf.PI) * 0.3f : 1f;
        h.raiz.localScale = Vector3.one * e;
    }

    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================

    // =====================================================================
    //  Criação da interface
    // =====================================================================

    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================

    void CriarInterface() // Cria o Canvas e HUD
    {
        GameObject canvasGO = new GameObject("Canvas HUD");
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvas.pixelPerfect = true;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        int nVidas = Mathf.Max(1, jogador.maxHealth);
        int largura = LARGURA_BARRA + (nVidas - 3) * VIDA_PASSO;

        // Box do Inventário
        Image painel = Criar(canvasGO.transform, "Barra HUD", CarregarSprite(PAINEL), 0, 0, largura, ALTURA_BARRA);
        barra = painel.rectTransform;
        barra.anchorMin = barra.anchorMax = barra.pivot = new Vector2(0.5f, 0f);   // prende a box do HUD
        barra.anchoredPosition = posicaoBarra;
        barra.sizeDelta = new Vector2(largura, ALTURA_BARRA) * escala;
        painel.type = Image.Type.Sliced;
        if (painel.sprite != null)
            painel.pixelsPerUnitMultiplier = scaler.referencePixelsPerUnit / (painel.sprite.pixelsPerUnit * escala);

        // Habilidades
        salto = CriarHabilidade("Salto Duplo", SLOT1_X, ICONE_SALTO_LIGADO, ICONE_SALTO_DESLIGADO, false);
        dash = CriarHabilidade("Dash", SLOT2_X, ICONE_DASH_LIGADO, ICONE_DASH_DESLIGADO, true);

        // Separadores Centrais
        Sprite sep = CarregarSprite(SEPARADOR);
        Criar(barra, "Separador 1", sep, SEPARADOR1_X, SEPARADOR_Y, 3, 18);
        Criar(barra, "Separador 2", sep, SEPARADOR2_X, SEPARADOR_Y, 3, 18);

        // Bateria
        Image bateria = Criar(barra, "Bateria", spriteBateria, BATERIA_X, BATERIA_Y, BATERIA_L, BATERIA_A); // tamanhos da bateria
        bateria.preserveAspect = true;
        numeroBaterias = CriarTexto(barra, "Numero Baterias", NUMERO_X, NUMERO_Y, SEPARADOR2_X - NUMERO_X, NUMERO_A,
                                    tamanhoTextoBaterias, Color.white, TextAlignmentOptions.MidlineLeft);
        numeroBaterias.overflowMode = TextOverflowModes.Overflow;
        numeroBaterias.enableVertexGradient = true;
        numeroBaterias.colorGradient = new VertexGradient(corTextoTopo, corTextoTopo, corTextoBase, corTextoBase);

        // Vidas
        Sprite sBrilhoVida = CriarSpriteBrilhoVida();
        vidas = new Vida[nVidas];
        for (int i = 0; i < nVidas; i++)
        {
            int x = VIDA_X + i * VIDA_PASSO;
            Vida v = new Vida();
            v.brilho = Criar(barra, "Vida " + (i + 1) + " Brilho", sBrilhoVida, x - 2, VIDA_Y - 2, VIDA_T + 4, VIDA_T + 4);
            v.outra = Criar(barra, "Vida " + (i + 1), sVidaVazia, x, VIDA_Y, VIDA_T, VIDA_T);
            v.cheia = Criar(barra, "Vida " + (i + 1) + " Cheia", sVidaCheia, x, VIDA_Y, VIDA_T, VIDA_T);
            vidas[i] = v;
        }

        // Box do Feedback
        GameObject caixaGO = new GameObject("Mensagem", typeof(RectTransform));
        caixaGO.transform.SetParent(canvasGO.transform, false);
        caixaMensagem = (RectTransform)caixaGO.transform;
        caixaMensagem.anchorMin = caixaMensagem.anchorMax = new Vector2(0.5f, 1f);
        caixaMensagem.pivot = new Vector2(0.5f, 1f);
        caixaMensagem.anchoredPosition = new Vector2(posicaoMensagem.x, -posicaoMensagem.y);
        caixaMensagem.sizeDelta = new Vector2(600f, tamanhoMensagem + margemMensagem * 1.4f);
        Image fundoMsg = caixaGO.AddComponent<Image>();
        fundoMsg.sprite = CriarSpriteCaixa(corBordaMensagem);
        fundoMsg.type = Image.Type.Sliced;
        fundoMsg.pixelsPerUnitMultiplier = 0.5f;
        fundoMsg.raycastTarget = false;
        grupoMensagem = caixaGO.AddComponent<CanvasGroup>();
        grupoMensagem.alpha = 0f;
        grupoMensagem.blocksRaycasts = false;

        // Texto Amarelo da Box Feedback
        GameObject msgGO = new GameObject("Texto", typeof(RectTransform));
        msgGO.transform.SetParent(caixaGO.transform, false);
        RectTransform rm = (RectTransform)msgGO.transform;
        // texto ocupa a caixa toda
        rm.anchorMin = Vector2.zero; rm.anchorMax = Vector2.one;
        rm.offsetMin = rm.offsetMax = Vector2.zero;
        textoMensagem = ConfigurarTexto(msgGO.AddComponent<TextMeshProUGUI>(), tamanhoMensagem, corMensagem, TextAlignmentOptions.Center);
    }

    // Cria um box para a habilidade (ligado, desligado, cooldown , locked) coloca as 4 todas no mesmo sitio
    Habilidade CriarHabilidade(string nome, int slotX, string caminhoLigado, string caminhoDesligado, bool comSegundos)
    {
        Habilidade h = new Habilidade();
        Sprite icone = CarregarSprite(caminhoLigado);

        h.slot = Criar(barra, nome, sSlotBloqueado, slotX, SLOT_Y, SLOT_T, SLOT_T);
        h.raiz = h.slot.rectTransform;
        Vector2 canto = h.raiz.anchoredPosition;
        h.raiz.pivot = new Vector2(0.5f, 0.5f);
        h.raiz.anchoredPosition = canto + new Vector2(SLOT_T, -SLOT_T) * 0.5f * escala;

        h.ligado = Criar(h.raiz, "Icone Ligado", icone, 3, 3, 16, 16);
        h.desligado = Criar(h.raiz, "Icone Desligado", CarregarSprite(caminhoDesligado), 3, 3, 16, 16);
        h.enche = Criar(h.raiz, "Icone Recarga", icone, 3, 3, 16, 16);
        h.enche.type = Image.Type.Filled;
        h.enche.fillMethod = Image.FillMethod.Vertical;
        h.enche.fillOrigin = (int)Image.OriginVertical.Bottom;
        h.bloqueado = Criar(h.raiz, "Cadeado", sBloqueado, 3, 3, 16, 16);

        if (comSegundos)
        {
            h.segundos = CriarTexto(h.raiz, "Segundos", 0, 0, SLOT_T, SLOT_T, 30f, Color.white, TextAlignmentOptions.Center);
            h.segundos.outlineWidth = 0.25f;
            h.segundos.outlineColor = new Color32(11, 7, 22, 255);
        }
        return h;
    }

    Image Criar(Transform pai, string nome, Sprite sprite, int x, int y, int w, int h)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, -y) * escala;
        rt.sizeDelta = new Vector2(w, h) * escala;
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        if (sprite == null) img.enabled = false;
        return img;
    }

    TextMeshProUGUI CriarTexto(Transform pai, string nome, int x, int y, int w, int h, float tamanhoFonte, Color cor, TextAlignmentOptions alinhamento)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, -y) * escala;
        rt.sizeDelta = new Vector2(w, h) * escala;
        TextMeshProUGUI t = ConfigurarTexto(go.AddComponent<TextMeshProUGUI>(), tamanhoFonte, cor, alinhamento);
        t.enableAutoSizing = true;      // encolhe se o número não couber (ex.: x12)
        t.fontSizeMax = t.fontSize;
        t.fontSizeMin = 10f;
        return t;
    }

    // Fonte, tamanho, cor e o alinhamento do texto
    TextMeshProUGUI ConfigurarTexto(TextMeshProUGUI t, float tamanhoFonte, Color cor, TextAlignmentOptions alinhamento)
    {
        bool pixel = fonte != null && fonte.name.Contains("RiftPixel");
        if (fonte != null)
            t.font = fonte;
        t.fontSize = pixel ? Mathf.Max(20f, Mathf.Round(tamanhoFonte / 10f) * 10f) : tamanhoFonte;
        t.fontStyle = pixel ? FontStyles.Normal : FontStyles.Bold;
        t.color = cor;
        t.alignment = alinhamento;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
        return t;
    }


    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================

    // =====================================================================
    // Sprites
    // =====================================================================

    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================
    // =====================================================================

    static Sprite CarregarSprite(string caminho)
    {
#if UNITY_EDITOR
        Sprite s = TeclasUI.CarregarNoEditor(caminho);
        if (s == null)
            Debug.LogWarning("[HUD] Não encontrei a sprite '" + caminho + "'.");
        return s;
#else
        SpritesDosCaminhos lista = Resources.Load<SpritesDosCaminhos>(SpritesDosCaminhos.NOME);
        return lista != null ? lista.Procurar(caminho) : null;
#endif
    }

    static Sprite[] Cortar(Sprite tira, int largura) // serve para colocar a  vida  em diferentes frames 
    {
        if (tira == null) return new Sprite[0];
        Rect r = tira.rect;
        int n = Mathf.Max(1, Mathf.RoundToInt(r.width / largura));
        Sprite[] frames = new Sprite[n];
        for (int i = 0; i < n; i++)
            frames[i] = Sprite.Create(tira.texture, new Rect(r.x + i * largura, r.y, largura, r.height),
                                      new Vector2(0.5f, 0.5f), tira.pixelsPerUnit, 0, SpriteMeshType.FullRect);
        return frames;
    }
    Sprite CriarSpriteBrilhoVida()
    {
        const int T = 16;
        Texture2D tex = new Texture2D(T, T, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        float c = (T - 1) / 2f;  // centro da sprite
        for (int y = 0; y < T; y++)
            for (int x = 0; x < T; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                float a = d >= 5.5f && d < 6.6f ? intensidadeBrilhoVida
                        : d >= 6.6f && d < 7.6f ? intensidadeBrilhoVida * 0.4f : 0f;
                tex.SetPixel(x, y, new Color(corBrilhoVida.r, corBrilhoVida.g, corBrilhoVida.b, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, T, T), new Vector2(0.5f, 0.5f), 16f);
    }

    static Sprite CriarSpriteCaixa(Color borda)
    {
        const int T = 24;   // tamanho 24 x 24
        const int B = 3;    // grossura da borda
        Texture2D tex = new Texture2D(T, T, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color fundo = new Color(10f / 255f, 12f / 255f, 28f / 255f, 0.92f);
        Color brilho = Color.Lerp(fundo, new Color(borda.r, borda.g, borda.b, 0.92f), 0.35f);
        for (int y = 0; y < T; y++)
            for (int x = 0; x < T; x++)
            {
                bool naBorda = x < B || y < B || x >= T - B || y >= T - B;
                bool juntoBorda = x == B || y == B || x == T - B - 1 || y == T - B - 1;
                tex.SetPixel(x, y, naBorda ? borda : (juntoBorda ? brilho : fundo));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, T, T), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(6, 6, 6, 6));
    }
}
