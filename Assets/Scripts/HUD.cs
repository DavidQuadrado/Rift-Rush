using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Põe este script num objeto vazio chamado "HUD".
// Ao carregar em Play, monta sozinho a barra de HUD em pixel art (Assets/UI/HUD_Barra),
// com as posições do LEIA-ME dessa pasta (barra nativa de 168x30 px, aumentada "escala" vezes):
//   [Salto Duplo] [Dash] | [Bateria do jogo] x N | ● ● ●
// Os números usam a mesma fonte das mensagens (RiftPixel).
// A barra fica em cima, ao centro; as mensagens aparecem logo por baixo.
public class HUD : MonoBehaviour
{
    // ===== CAMINHOS DAS SPRITES (pasta Assets/UI/HUD_Barra) =====
    const string PASTA = "Assets/UI/HUD_Barra/";
    public const string PAINEL          = PASTA + "Painel/painel_9slice_48x24.png";
    public const string SEPARADOR       = PASTA + "Painel/separador_3x18.png";
    public const string SLOT_ATIVO      = PASTA + "Slots/slot_habilidade_ativo_22x22.png";
    public const string SLOT_NORMAL     = PASTA + "Slots/slot_habilidade_normal_22x22.png";
    public const string SLOT_BLOQUEADO  = PASTA + "Slots/slot_habilidade_bloqueado_22x22.png";
    // ícones das habilidades (Assets/Sprites): ligado = pronta a usar, desligado = em espera
    public const string ICONE_SALTO_LIGADO    = "Assets/Sprites/icone_duplo_salto_ligado_16x16.png";
    public const string ICONE_SALTO_DESLIGADO = "Assets/Sprites/icone_duplo_salto_desligado_16x16.png";
    public const string ICONE_DASH_LIGADO     = "Assets/Sprites/icone_dash_ligado_16x16.png";
    public const string ICONE_DASH_DESLIGADO  = "Assets/Sprites/icone_dash_desligado_16x16.png";
    public const string ICONE_BLOQUEADO = PASTA + "Habilidades/icone_bloqueado_16x16.png";
    public const string BATERIA_JOGO    = "Assets/Sprites/Bateria.png#Icon10_35_0";   // a mesma bateria que se apanha no nível
    public const string VIDA_CHEIA      = PASTA + "Vidas/vida_cheia_12x12.png";
    public const string VIDA_VAZIA      = PASTA + "Vidas/vida_vazia_12x12.png";
    public const string VIDA_PERDER     = PASTA + "Vidas/vida_perder_12x12_4frames.png";

    // Usado por Assets/Editor/IncluirBotoesNaBuild.cs para estas sprites irem para a build
    public static string[] TodosCaminhos()
    {
        return new[] { PAINEL, SEPARADOR, SLOT_ATIVO, SLOT_NORMAL, SLOT_BLOQUEADO, ICONE_SALTO_LIGADO, ICONE_SALTO_DESLIGADO,
                       ICONE_DASH_LIGADO, ICONE_DASH_DESLIGADO, ICONE_BLOQUEADO, BATERIA_JOGO,
                       VIDA_CHEIA, VIDA_VAZIA, VIDA_PERDER };
    }

    [Header("Jogador")]
    [Tooltip("Se ficar vazio, procura o objeto com a Tag 'Player'")]
    public PlayerMovement jogador;
    [Tooltip("Sprite da bateria (a mesma que se apanha no nível). Se ficar vazia, usa Sprites/Bateria.png")]
    public Sprite spriteBateria;

    [Header("Barra")]
    [Tooltip("Quantas vezes a barra nativa (168x30 px) é aumentada, num ecrã de 1920x1080. 4 = 672x120.")]
    public int escala = 4;
    [Tooltip("Distância da barra ao topo do ecrã (ecrã de referência 1920x1080). As mensagens ficam logo por baixo.")]
    public float distanciaTopo = 30f;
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
    public float tamanhoNumero = 40f;
    [Tooltip("Tamanho do 'x' em relação ao número (1 = igual)")]
    [Range(0.3f, 1f)] public float tamanhoX = 0.7f;
    [Tooltip("Espaço entre o 'x' e o número (em 'em': 0.1 = 10% da largura de uma letra)")]
    [Range(0f, 1f)] public float espacoXNumero = 0.1f;
    [Tooltip("Largura fixa de cada algarismo (em 'em'), para o número não mudar de sítio quando o valor muda")]
    [Range(0.3f, 1.2f)] public float larguraAlgarismo = 0.75f;

    [Header("Mensagens (caixa néon, igual aos menus)")]
    public Color corMensagem = new Color(1f, 0.8235294f, 0.24705882f, 1f);
    [Tooltip("Cor da borda da caixa das mensagens")]
    public Color corBordaMensagem = new Color(0f, 0.9f, 1f, 1f);
    [Tooltip("Tamanho do texto das mensagens (com a fonte pixel usa múltiplos de 10)")]
    public float tamanhoMensagem = 40f;
    [Tooltip("Espaço entre o texto e a borda da caixa")]
    public float margemMensagem = 26f;

    // ----- Posições do LEIA-ME (píxeis nativos, a partir do canto superior esquerdo da barra) -----
    const int LARGURA_BARRA = 168, ALTURA_BARRA = 30;
    const int SLOT1_X = 5, SLOT2_X = 30, SLOT_Y = 4, SLOT_T = 22;
    const int SEPARADOR1_X = 55, SEPARADOR2_X = 95, SEPARADOR_Y = 6;
    const int BATERIA_X = 61, BATERIA_Y = 7, BATERIA_L = 14, BATERIA_A = 16;   // caixa onde a bateria do jogo cabe (centrada no sítio da original)
    const int NUMERO_Y = 5, NUMERO_A = 20;   // "x N": começa logo a seguir à bateria (ver CriarInterface), centrado na altura da barra
    const int VIDA_X = 104, VIDA_Y = 9, VIDA_PASSO = 16, VIDA_T = 12;

    // Sprites
    Sprite sSlotAtivo, sSlotNormal, sSlotBloqueado, sBloqueado, sVidaCheia, sVidaVazia;
    Sprite[] sPerderVida;

    // Elementos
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
        public Image ligado;        // ícone ligado (pronta a usar)
        public Image desligado;     // ícone desligado (a recarregar / já usada)
        public Image enche;         // ícone ligado que enche de baixo para cima (recarga)
        public Image bloqueado;     // cadeado
        public TextMeshProUGUI segundos;   // segundos por cima do ícone (só no dash)
        public float popAte;
    }

    class Vida
    {
        public Image cheia;         // 12x12
        public Image brilho;        // anel verde à volta (16x16)
        public Image outra;         // vazia / animação de perder (12x12)
        public float perdeuEm = -1f;
    }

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
        // ----- Número de baterias -----
        if (jogador.batteries != ultimasBaterias)
        {
            ultimasBaterias = jogador.batteries;
            // "x" mais pequeno (subido para ficar a meia altura do número), um espaço curto e o número
            System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture;
            float subir = 0.35f * (1f - tamanhoX);   // em "em": centra o x pequeno na altura do número
            // com 1 algarismo fica sempre no tamanho escolhido; só encolhe se tiver 2 ou mais algarismos
            numeroBaterias.enableAutoSizing = ultimasBaterias >= 10;
            if (!numeroBaterias.enableAutoSizing) numeroBaterias.fontSize = numeroBaterias.fontSizeMax;
            numeroBaterias.text = "<size=" + Mathf.RoundToInt(tamanhoX * 100f) + "%><voffset=" + subir.ToString("0.###", ci) + "em>x</voffset></size>"
                                + "<space=" + espacoXNumero.ToString("0.###", ci) + "em>"
                                + "<mspace=" + larguraAlgarismo.ToString("0.###", ci) + "em>" + ultimasBaterias + "</mspace>";   // algarismos todos da mesma largura: não mexe quando o valor muda
        }

        // ----- Vidas -----
        if (ultimaVida != -1 && jogador.health < ultimaVida)
            for (int i = jogador.health; i < ultimaVida && i < vidas.Length; i++)
                vidas[i].perdeuEm = Time.time;
        if (ultimaVida != -1 && jogador.health > ultimaVida)
            for (int i = ultimaVida; i < jogador.health && i < vidas.Length; i++)
                vidas[i].perdeuEm = -1f;   // recuperou a vida (ex.: respawn)
        ultimaVida = jogador.health;

        float pulso = 0.75f + 0.25f * Mathf.Sin(Time.time * 4f);   // o brilho "respira" devagar
        for (int i = 0; i < vidas.Length; i++)
        {
            Vida v = vidas[i];
            bool cheia = i < jogador.health;
            v.cheia.enabled = cheia;
            v.brilho.enabled = cheia;
            v.brilho.color = new Color(1f, 1f, 1f, pulso);
            v.outra.enabled = !cheia;
            if (cheia) continue;

            // animação de perder (4 frames) e depois fica vazia
            int frame = v.perdeuEm < 0f ? int.MaxValue : Mathf.FloorToInt((Time.time - v.perdeuEm) / duracaoFramePerderVida);
            v.outra.sprite = frame < sPerderVida.Length ? sPerderVida[frame] : sVidaVazia;
        }

        // ----- Deteta quando uma habilidade é desbloqueada -----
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

        // ----- Salto duplo: ligado quando está pronto, desligado depois de usado -----
        if (!temSaltoDuplo) MostrarBloqueada(salto);
        else MostrarHabilidade(salto, jogador.DoubleJumpAvailable ? 1f : 0f, 0);
        Pop(salto);

        // ----- Dash: enquanto recarrega, o ícone enche de baixo para cima e mostra os segundos -----
        if (!temDash) MostrarBloqueada(dash);
        else
        {
            float frac = jogador.DashCooldownFraction;
            MostrarHabilidade(dash, 1f - frac, frac > 0f ? Mathf.CeilToInt(jogador.DashSecondsRemaining) : 0);
        }
        Pop(dash);

        // ----- Mensagem (aparece e desaparece suavemente, a caixa ajusta-se ao texto) -----
        string msg = jogador.CurrentMessage;
        if (msg != "" && msg != ultimaMensagem)
        {
            textoMensagem.text = msg;
            textoMensagem.ForceMeshUpdate();
            float largura = Mathf.Max(220f, textoMensagem.preferredWidth + margemMensagem * 2f);
            float altura = Mathf.Max(tamanhoMensagem, textoMensagem.preferredHeight);   // cresce se a mensagem tiver 2 linhas
            caixaMensagem.sizeDelta = new Vector2(largura, altura + margemMensagem * 1.4f);
            popMensagemAte = Time.unscaledTime + 0.12f;
        }
        ultimaMensagem = msg;
        grupoMensagem.alpha = Mathf.MoveTowards(grupoMensagem.alpha, msg != "" ? 1f : 0f, Time.unscaledDeltaTime * 8f);
        float escalaMsg = Time.unscaledTime < popMensagemAte ? 1.08f : 1f;
        caixaMensagem.localScale = Vector3.Lerp(caixaMensagem.localScale, Vector3.one * escalaMsg, Time.unscaledDeltaTime * 20f);
    }

    // enchimento: 1 = pronta (slot ativo + ícone ligado); < 1 = em espera (slot normal + ícone desligado, com o ligado a encher)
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

    void MostrarBloqueada(Habilidade h)
    {
        h.slot.sprite = sSlotBloqueado;
        h.bloqueado.enabled = true;
        h.ligado.enabled = h.desligado.enabled = h.enche.enabled = false;
        if (h.segundos != null) h.segundos.text = "";
    }

    // O slot cresce e volta ao normal quando a habilidade é desbloqueada
    static void Pop(Habilidade h)
    {
        float resta = h.popAte - Time.time;
        float e = resta > 0f ? 1f + Mathf.Sin((1f - resta / 0.4f) * Mathf.PI) * 0.3f : 1f;
        h.raiz.localScale = Vector3.one * e;
    }

    // =====================================================================
    //  Criação da interface
    // =====================================================================

    void CriarInterface()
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
        int largura = LARGURA_BARRA + (nVidas - 3) * VIDA_PASSO;   // a barra cresce se houver mais de 3 vidas

        // ----- Barra (painel 9-slice) -----
        Image painel = Criar(canvasGO.transform, "Barra HUD", CarregarSprite(PAINEL), 0, 0, largura, ALTURA_BARRA);
        barra = painel.rectTransform;
        barra.anchorMin = barra.anchorMax = barra.pivot = new Vector2(0.5f, 1f);
        barra.anchoredPosition = new Vector2(0f, -distanciaTopo);
        barra.sizeDelta = new Vector2(largura, ALTURA_BARRA) * escala;
        painel.type = Image.Type.Sliced;
        if (painel.sprite != null)   // borda de 8 px nativos -> 8 * escala no ecrã
            painel.pixelsPerUnitMultiplier = scaler.referencePixelsPerUnit / (painel.sprite.pixelsPerUnit * escala);

        // ----- Habilidades -----
        salto = CriarHabilidade("Salto Duplo", SLOT1_X, ICONE_SALTO_LIGADO, ICONE_SALTO_DESLIGADO, false);
        dash = CriarHabilidade("Dash", SLOT2_X, ICONE_DASH_LIGADO, ICONE_DASH_DESLIGADO, true);

        // ----- Separadores -----
        Sprite sep = CarregarSprite(SEPARADOR);
        Criar(barra, "Separador 1", sep, SEPARADOR1_X, SEPARADOR_Y, 3, 18);
        Criar(barra, "Separador 2", sep, SEPARADOR2_X, SEPARADOR_Y, 3, 18);

        // ----- Bateria (a do jogo) + "x N" (mesma fonte das mensagens) -----
        Image bateria = Criar(barra, "Bateria", spriteBateria, BATERIA_X, BATERIA_Y, BATERIA_L, BATERIA_A);
        bateria.preserveAspect = true;
        // O texto começa à direita da bateria com o MESMO espaço que há entre o separador e a bateria
        float larguraBateria = BATERIA_L;
        if (spriteBateria != null && spriteBateria.rect.height > 0f)
            larguraBateria = Mathf.Min(BATERIA_L, BATERIA_A * spriteBateria.rect.width / spriteBateria.rect.height);
        float bateriaEsq = BATERIA_X + (BATERIA_L - larguraBateria) * 0.5f;   // onde o desenho da bateria começa
        float bateriaDir = bateriaEsq + larguraBateria;                        // e onde acaba
        float espaco = bateriaEsq - (SEPARADOR1_X + 3);                        // espaço separador -> bateria
        int numeroX = Mathf.RoundToInt(bateriaDir + espaco);
        numeroBaterias = CriarTexto(barra, "Numero Baterias", numeroX, NUMERO_Y, SEPARADOR2_X - numeroX, NUMERO_A,
                                    tamanhoNumero, Color.white, TextAlignmentOptions.MidlineLeft);
        numeroBaterias.overflowMode = TextOverflowModes.Overflow;
        numeroBaterias.enableVertexGradient = true;
        numeroBaterias.colorGradient = new VertexGradient(corTextoTopo, corTextoTopo, corTextoBase, corTextoBase);

        // ----- Vidas -----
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

        // ----- Mensagens (ao centro, logo por baixo da barra), numa caixa néon como a dos menus -----
        GameObject caixaGO = new GameObject("Mensagem", typeof(RectTransform));
        caixaGO.transform.SetParent(canvasGO.transform, false);
        caixaMensagem = (RectTransform)caixaGO.transform;
        caixaMensagem.anchorMin = caixaMensagem.anchorMax = new Vector2(0.5f, 1f);
        caixaMensagem.pivot = new Vector2(0.5f, 1f);   // preso pelo topo: com 2 linhas cresce para baixo
        caixaMensagem.anchoredPosition = new Vector2(0f, -(distanciaTopo + ALTURA_BARRA * escala + 30f));
        caixaMensagem.sizeDelta = new Vector2(600f, tamanhoMensagem + margemMensagem * 1.4f);
        Image fundoMsg = caixaGO.AddComponent<Image>();
        fundoMsg.sprite = CriarSpriteCaixaNeon(corBordaMensagem);
        fundoMsg.type = Image.Type.Sliced;
        fundoMsg.pixelsPerUnitMultiplier = 0.5f;   // borda com o dobro da grossura (estilo pixel)
        fundoMsg.raycastTarget = false;
        grupoMensagem = caixaGO.AddComponent<CanvasGroup>();
        grupoMensagem.alpha = 0f;
        grupoMensagem.blocksRaycasts = false;

        GameObject msgGO = new GameObject("Texto", typeof(RectTransform));
        msgGO.transform.SetParent(caixaGO.transform, false);
        RectTransform rm = (RectTransform)msgGO.transform;
        rm.anchorMin = Vector2.zero; rm.anchorMax = Vector2.one;
        rm.offsetMin = rm.offsetMax = Vector2.zero;
        textoMensagem = ConfigurarTexto(msgGO.AddComponent<TextMeshProUGUI>(), tamanhoMensagem, corMensagem, TextAlignmentOptions.Center);
    }

    Habilidade CriarHabilidade(string nome, int slotX, string caminhoLigado, string caminhoDesligado, bool comSegundos)
    {
        Habilidade h = new Habilidade();
        Sprite icone = CarregarSprite(caminhoLigado);

        // raiz = o próprio slot, com o pivot ao centro para o "pop" crescer a partir do meio
        h.slot = Criar(barra, nome, sSlotBloqueado, slotX, SLOT_Y, SLOT_T, SLOT_T);
        h.raiz = h.slot.rectTransform;
        Vector2 canto = h.raiz.anchoredPosition;
        h.raiz.pivot = new Vector2(0.5f, 0.5f);
        h.raiz.anchoredPosition = canto + new Vector2(SLOT_T, -SLOT_T) * 0.5f * escala;

        // dentro do slot (coordenadas relativas ao canto superior esquerdo do slot)
        h.ligado = Criar(h.raiz, "Icone Ligado", icone, 3, 3, 16, 16);
        h.desligado = Criar(h.raiz, "Icone Desligado", CarregarSprite(caminhoDesligado), 3, 3, 16, 16);
        h.enche = Criar(h.raiz, "Icone Recarga", icone, 3, 3, 16, 16);
        h.enche.type = Image.Type.Filled;
        h.enche.fillMethod = Image.FillMethod.Vertical;
        h.enche.fillOrigin = (int)Image.OriginVertical.Bottom;
        h.bloqueado = Criar(h.raiz, "Cadeado", sBloqueado, 3, 3, 16, 16);

        if (comSegundos)   // segundos que faltam, ao centro do slot (mesma fonte das mensagens)
        {
            h.segundos = CriarTexto(h.raiz, "Segundos", 0, 0, SLOT_T, SLOT_T, 30f, Color.white, TextAlignmentOptions.Center);
            h.segundos.outlineWidth = 0.25f;   // contorno escuro para se ler por cima do ícone
            h.segundos.outlineColor = new Color32(11, 7, 22, 255);
        }
        return h;
    }

    // Imagem posicionada em píxeis nativos (x, y a partir do canto superior esquerdo do pai)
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

    // Texto posicionado em píxeis nativos, como as imagens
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
    //  Sprites
    // =====================================================================

    // No editor lê a sprite do caminho; na build lê da lista criada por IncluirBotoesNaBuild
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

    // Corta uma tira de frames (lado a lado) em sprites de "largura" píxeis cada
    static Sprite[] Cortar(Sprite tira, int largura)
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

    // Anel verde em pixel art (16x16) à volta da vida: 1 px mais forte junto à bola e 1 px mais fraco por fora
    Sprite CriarSpriteBrilhoVida()
    {
        const int T = 16;
        Texture2D tex = new Texture2D(T, T, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        float c = (T - 1) / 2f;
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

    // Caixa néon (fundo escuro + borda com um pixel de brilho por dentro), feita por código
    static Sprite CriarSpriteCaixaNeon(Color borda)
    {
        const int T = 24;
        const int B = 3;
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
