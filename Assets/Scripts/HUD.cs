using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Põe este script num objeto vazio chamado "HUD".
// Ao carregar em Play, cria sozinho um painel com:
//   [Dash] [Salto Duplo]   [Bateria x N]   (vida) (vida) (vida)
// O painel fica sempre ao centro, no topo do ecrã.
public class HUD : MonoBehaviour
{
    [Header("Jogador")]
    [Tooltip("Se ficar vazio, procura o objeto com a Tag 'Player'")]
    public PlayerMovement jogador;

    [Header("Sprites")]
    public Sprite spriteBateria;
    public Sprite spriteDash;
    public Sprite spriteDoubleJump;

    [Header("Fonte (opcional)")]
    public TMP_FontAsset fonte;

    [Header("Posição")]
    [Tooltip("Distância ao topo do ecrã (ecrã de referência 1920x1080)")]
    public float distanciaTopo = 30f;

    [Header("Tamanhos (ecrã de referência 1920x1080)")]
    public float tamanhoHabilidade = 88f;
    public float tamanhoBateria = 70f;
    public float tamanhoNumero = 58f;
    public float tamanhoVida = 48f;
    [Tooltip("Espaço entre elementos do mesmo grupo")]
    public float espaco = 12f;
    [Tooltip("Espaço entre grupos (habilidades | bateria | vidas)")]
    public float espacoGrupos = 34f;
    [Tooltip("Margem interior do painel")]
    public float margemPainel = 16f;

    [Header("Cores")]
    public bool mostrarPainel = true;
    public Color corPainel = new Color(0f, 0f, 0f, 0.45f);
    public Color corSlot = new Color(0.1f, 0.1f, 0.12f, 0.95f);
    public Color corVidaCheia = new Color(0.25f, 1f, 0.6f, 1f);
    public Color corVidaVazia = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color corCooldown = new Color(0f, 0f, 0f, 0.72f);
    public Color corNumero = Color.white;
    public Color corMensagem = Color.yellow;

    [Header("Mensagens (caixa néon, igual aos menus)")]
    [Tooltip("Cor da borda da caixa das mensagens")]
    public Color corBordaMensagem = new Color(0f, 0.9f, 1f, 1f);
    [Tooltip("Tamanho do texto das mensagens (com a fonte pixel usa múltiplos de 10)")]
    public float tamanhoMensagem = 40f;
    [Tooltip("Espaço entre o texto e a borda da caixa")]
    public float margemMensagem = 26f;

    [Header("Habilidades bloqueadas")]
    [Tooltip("Ligado = o quadrado fica vazio até apanhar a habilidade. Desligado = mostra o ícone escurecido.")]
    public bool esconderBloqueadas = true;
    [Tooltip("Transparência do ícone bloqueado (só se 'Esconder Bloqueadas' estiver desligado)")]
    [Range(0f, 1f)] public float alphaBloqueada = 0.15f;
    [Tooltip("Efeito de 'pop' quando a habilidade é desbloqueada")]
    public bool efeitoAoDesbloquear = true;

    // Sprites geradas
    private Sprite spriteCirculo;
    private Sprite spriteOrbe;
    private Sprite spriteQuadradoRedondo;
    private Sprite spritePainel;

    // Elementos
    private RectTransform painel;
    private TextMeshProUGUI textoBaterias;
    private TextMeshProUGUI textoMensagem;
    private RectTransform caixaMensagem;
    private CanvasGroup grupoMensagem;
    private string ultimaMensagem = "";
    private float popMensagemAte = 0f;
    private Image[] orbesVida;
    private Image iconeDash, cooldownDash;
    private TextMeshProUGUI segundosDash;
    private Image iconeDoubleJump, cooldownDoubleJump;

    // Para o efeito de desbloquear
    private bool tinhaDash, tinhaSaltoDuplo, primeiraVez = true;
    private float popDashAte, popSaltoAte;

    private int ultimaVida = -1;
    private float flashVidaAte = 0f;
    private int vidaPerdidaIndice = -1;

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

        spriteCirculo = CriarSpriteCirculo(128);
        spriteOrbe = CriarSpriteOrbe(128);
        spriteQuadradoRedondo = CriarSpriteQuadradoRedondo(128, 22, false);
        spritePainel = CriarSpriteQuadradoRedondo(64, 18, true);

        CriarInterface();
    }

    void Update()
    {
        // ----- Baterias -----
        textoBaterias.text = "x " + jogador.batteries;

        // ----- Vidas -----
        if (ultimaVida != -1 && jogador.health < ultimaVida)
        {
            vidaPerdidaIndice = jogador.health;
            flashVidaAte = Time.time + 0.35f;
        }
        ultimaVida = jogador.health;

        float pulso = (Mathf.Sin(Time.time * 4f) + 1f) * 0.5f;

        for (int i = 0; i < orbesVida.Length; i++)
        {
            Image orbe = orbesVida[i];

            if (i < jogador.health)
            {
                orbe.color = Color.Lerp(corVidaCheia * 0.85f, corVidaCheia, pulso);
                orbe.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.95f, 1.05f, pulso);
            }
            else if (i == vidaPerdidaIndice && Time.time < flashVidaAte)
            {
                orbe.color = new Color(1f, 0.25f, 0.25f, 1f);
                orbe.rectTransform.localScale = Vector3.one * 1.2f;
            }
            else
            {
                orbe.color = corVidaVazia;
                orbe.rectTransform.localScale = Vector3.one * 0.85f;
            }
        }

        // ----- Deteta quando uma habilidade é desbloqueada -----
        bool temDash = jogador.canDash;
        bool temSaltoDuplo = jogador.canDoubleJump;

        if (!primeiraVez && efeitoAoDesbloquear)
        {
            if (temDash && !tinhaDash) popDashAte = Time.time + 0.4f;
            if (temSaltoDuplo && !tinhaSaltoDuplo) popSaltoAte = Time.time + 0.4f;
        }
        tinhaDash = temDash;
        tinhaSaltoDuplo = temSaltoDuplo;
        primeiraVez = false;

        // ----- Dash -----
        if (temDash)
        {
            MostrarIcone(iconeDash, true);
            float fracDash = jogador.DashCooldownFraction;
            cooldownDash.fillAmount = fracDash;
            SetAlpha(iconeDash, fracDash > 0f ? 0.45f : 1f);
            segundosDash.text = fracDash > 0f ? Mathf.CeilToInt(jogador.DashSecondsRemaining).ToString() : "";
        }
        else
        {
            MostrarIcone(iconeDash, false);
            cooldownDash.fillAmount = 0f;
            segundosDash.text = "";
        }
        Pop(iconeDash, popDashAte);

        // ----- Salto duplo -----
        if (temSaltoDuplo)
        {
            MostrarIcone(iconeDoubleJump, true);
            bool djPronto = jogador.DoubleJumpAvailable;
            cooldownDoubleJump.fillAmount = djPronto ? 0f : 1f;
            SetAlpha(iconeDoubleJump, djPronto ? 1f : 0.45f);
        }
        else
        {
            MostrarIcone(iconeDoubleJump, false);
            cooldownDoubleJump.fillAmount = 0f;
        }
        Pop(iconeDoubleJump, popSaltoAte);

        // ----- Mensagem (aparece e desaparece suavemente, a caixa ajusta-se ao texto) -----
        string msg = jogador.CurrentMessage;
        if (msg != "" && msg != ultimaMensagem)
        {
            textoMensagem.text = msg;
            textoMensagem.ForceMeshUpdate();
            float largura = Mathf.Max(220f, textoMensagem.preferredWidth + margemMensagem * 2f);
            caixaMensagem.sizeDelta = new Vector2(largura, tamanhoMensagem + margemMensagem * 1.4f);
            popMensagemAte = Time.unscaledTime + 0.12f;
        }
        ultimaMensagem = msg;
        grupoMensagem.alpha = Mathf.MoveTowards(grupoMensagem.alpha, msg != "" ? 1f : 0f, Time.unscaledDeltaTime * 8f);
        float escala = Time.unscaledTime < popMensagemAte ? 1.08f : 1f;
        caixaMensagem.localScale = Vector3.Lerp(caixaMensagem.localScale, Vector3.one * escala, Time.unscaledDeltaTime * 20f);
    }

    // =====================================================================
    //  Criação da interface
    // =====================================================================

    void CriarInterface()
    {
        // Canvas
        GameObject canvasGO = new GameObject("Canvas HUD");
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Painel
        GameObject painelGO = new GameObject("Painel");
        painelGO.transform.SetParent(canvasGO.transform, false);
        painel = painelGO.AddComponent<RectTransform>();

        Image fundo = painelGO.AddComponent<Image>();
        fundo.sprite = spritePainel;
        fundo.type = Image.Type.Sliced;
        fundo.color = mostrarPainel ? corPainel : Color.clear;
        fundo.raycastTarget = false;

        float altura = Mathf.Max(tamanhoHabilidade, tamanhoBateria, tamanhoVida) + margemPainel * 2f;
        float x = margemPainel;

        // ----- Habilidades -----
        for (int i = 0; i < 2; i++)
        {
            Image slot = CriarNoPainel("Habilidade" + (i + 1), x, new Vector2(tamanhoHabilidade, tamanhoHabilidade), spriteQuadradoRedondo, corSlot);

            if (i == 0)
            {
                iconeDash = CriarIcone(slot.rectTransform, spriteDash, "DASH");
                cooldownDash = CriarCooldown(slot.rectTransform);
                segundosDash = CriarTexto(slot.rectTransform, "Segundos", new Vector2(tamanhoHabilidade, tamanhoHabilidade),
                    tamanhoHabilidade * 0.45f, Color.white, TextAlignmentOptions.Center);
            }
            else if (i == 1)
            {
                iconeDoubleJump = CriarIcone(slot.rectTransform, spriteDoubleJump, "2x");
                cooldownDoubleJump = CriarCooldown(slot.rectTransform);
            }

            x += tamanhoHabilidade + espaco;
        }
        x += espacoGrupos - espaco;

        // ----- Bateria + número -----
        if (spriteBateria != null)
        {
            Image bat = CriarNoPainel("IconeBateria", x, new Vector2(tamanhoBateria, tamanhoBateria), spriteBateria, Color.white);
            bat.preserveAspect = true;
            x += tamanhoBateria + 4f;
        }

        float larguraNumero = tamanhoNumero * 2.4f;
        GameObject numGO = new GameObject("NumeroBaterias");
        numGO.transform.SetParent(painel, false);
        RectTransform numRT = numGO.AddComponent<RectTransform>();
        PosicionarNoPainel(numRT, x, new Vector2(larguraNumero, tamanhoNumero * 1.3f));
        textoBaterias = ConfigurarTexto(numGO.AddComponent<TextMeshProUGUI>(), tamanhoNumero, corNumero, TextAlignmentOptions.Left);
        x += larguraNumero + espacoGrupos - 20f;

        // ----- Vidas -----
        int nVidas = Mathf.Max(1, jogador.maxHealth);
        orbesVida = new Image[nVidas];
        for (int i = 0; i < nVidas; i++)
        {
            Image fundoVida = CriarNoPainel("Vida" + (i + 1), x, new Vector2(tamanhoVida, tamanhoVida), spriteCirculo, corSlot);
            orbesVida[i] = CriarDentro(fundoVida.rectTransform, "Energia", new Vector2(tamanhoVida, tamanhoVida) * 0.74f, spriteOrbe, corVidaCheia);
            x += tamanhoVida + espaco;
        }
        x += margemPainel - espaco;

        // Tamanho e posição do painel
        painel.sizeDelta = new Vector2(x, altura);
        // Sempre centrado, no topo
        painel.anchorMin = painel.anchorMax = painel.pivot = new Vector2(0.5f, 1f);
        painel.anchoredPosition = new Vector2(0f, -distanciaTopo);

        // ----- Mensagens (ao centro, logo por baixo do painel), numa caixa néon como a dos menus -----
        GameObject caixaGO = new GameObject("Mensagem");
        caixaGO.transform.SetParent(canvasGO.transform, false);
        caixaMensagem = caixaGO.AddComponent<RectTransform>();
        caixaMensagem.anchorMin = caixaMensagem.anchorMax = new Vector2(0.5f, 1f);
        caixaMensagem.pivot = new Vector2(0.5f, 0.5f);
        caixaMensagem.anchoredPosition = new Vector2(0f, -(distanciaTopo + altura + 30f + (tamanhoMensagem + margemMensagem * 1.4f) * 0.5f));
        caixaMensagem.sizeDelta = new Vector2(600f, tamanhoMensagem + margemMensagem * 1.4f);
        Image fundoMsg = caixaGO.AddComponent<Image>();
        fundoMsg.sprite = CriarSpriteCaixaNeon(corBordaMensagem);
        fundoMsg.type = Image.Type.Sliced;
        fundoMsg.pixelsPerUnitMultiplier = 0.5f;   // borda com o dobro da grossura (estilo pixel)
        fundoMsg.raycastTarget = false;
        grupoMensagem = caixaGO.AddComponent<CanvasGroup>();
        grupoMensagem.alpha = 0f;
        grupoMensagem.blocksRaycasts = false;

        GameObject msgGO = new GameObject("Texto");
        msgGO.transform.SetParent(caixaGO.transform, false);
        RectTransform rm = msgGO.AddComponent<RectTransform>();
        rm.anchorMin = Vector2.zero; rm.anchorMax = Vector2.one;
        rm.offsetMin = rm.offsetMax = Vector2.zero;
        textoMensagem = ConfigurarTexto(msgGO.AddComponent<TextMeshProUGUI>(), tamanhoMensagem, corMensagem, TextAlignmentOptions.Center);
        textoMensagem.outlineWidth = 0f;
    }

    // Caixa néon (fundo escuro + borda ciano com um pixel de brilho por dentro), feita por código
    Sprite CriarSpriteCaixaNeon(Color borda)
    {
        const int T = 24;
        const int B = 3;
        Texture2D tex = new Texture2D(T, T, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color fundo = new Color(10f / 255f, 12f / 255f, 28f / 255f, 0.92f);
        Color brilho = Color.Lerp(fundo, new Color(borda.r, borda.g, borda.b, 0.92f), 0.35f);
        for (int y = 0; y < T; y++)
        {
            for (int x = 0; x < T; x++)
            {
                bool naBorda = x < B || y < B || x >= T - B || y >= T - B;
                bool juntoBorda = x == B || y == B || x == T - B - 1 || y == T - B - 1;
                tex.SetPixel(x, y, naBorda ? borda : (juntoBorda ? brilho : fundo));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, T, T), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(6, 6, 6, 6));
    }

    // Ícone dentro do quadrado (ou texto se não houver sprite)
    Image CriarIcone(RectTransform slot, Sprite sprite, string textoAlternativo)
    {
        float t = tamanhoHabilidade - 8f;

        if (sprite != null)
        {
            Image img = CriarDentro(slot, "Icone", new Vector2(t, t), sprite, Color.white);
            img.preserveAspect = true;
            return img;
        }

        Image vazio = CriarDentro(slot, "Icone", new Vector2(t, t), spriteQuadradoRedondo, new Color(1f, 1f, 1f, 0f));
        TextMeshProUGUI txt = CriarTexto(vazio.rectTransform, "Texto", new Vector2(t, t), tamanhoHabilidade * 0.28f, Color.white, TextAlignmentOptions.Center);
        txt.text = textoAlternativo;
        return vazio;
    }

    // Sombra que "roda" como um relógio enquanto a habilidade recarrega
    Image CriarCooldown(RectTransform slot)
    {
        Image img = CriarDentro(slot, "Cooldown", new Vector2(tamanhoHabilidade, tamanhoHabilidade), spriteQuadradoRedondo, corCooldown);
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Radial360;
        img.fillOrigin = (int)Image.Origin360.Top;
        img.fillClockwise = false;
        img.fillAmount = 0f;
        return img;
    }

    // Elemento alinhado da esquerda para a direita dentro do painel
    Image CriarNoPainel(string nome, float x, Vector2 tamanho, Sprite sprite, Color cor)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(painel, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        PosicionarNoPainel(rt, x, tamanho);

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = cor;
        img.raycastTarget = false;
        return img;
    }

    void PosicionarNoPainel(RectTransform rt, float x, Vector2 tamanho)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = new Vector2(x, 0f);
        rt.sizeDelta = tamanho;
    }

    // Elemento centrado dentro de outro
    Image CriarDentro(RectTransform pai, string nome, Vector2 tamanho, Sprite sprite, Color cor)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = tamanho;

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = cor;
        img.raycastTarget = false;
        return img;
    }

    TextMeshProUGUI CriarTexto(RectTransform pai, string nome, Vector2 tamanho, float tamanhoFonte, Color cor, TextAlignmentOptions alinhamento)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = tamanho;
        return ConfigurarTexto(go.AddComponent<TextMeshProUGUI>(), tamanhoFonte, cor, alinhamento);
    }

    TextMeshProUGUI ConfigurarTexto(TextMeshProUGUI t, float tamanhoFonte, Color cor, TextAlignmentOptions alinhamento)
    {
        bool pixel = fonte != null && fonte.name.Contains("RiftPixel");
        if (fonte != null)
            t.font = fonte;
        // com a fonte pixel: tamanhos múltiplos de 10 (letras nítidas) e sem negrito falso
        t.fontSize = pixel ? Mathf.Max(20f, Mathf.Round(tamanhoFonte / 10f) * 10f) : tamanhoFonte;
        t.fontStyle = pixel ? FontStyles.Normal : FontStyles.Bold;
        t.color = cor;
        t.alignment = alinhamento;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.raycastTarget = false;
        t.outlineWidth = 0.3f;
        t.outlineColor = Color.black;
        return t;
    }

    // Habilidade bloqueada: quadrado vazio (ou ícone muito escuro)
    void MostrarIcone(Image icone, bool desbloqueada)
    {
        if (icone == null) return;

        if (esconderBloqueadas)
        {
            if (icone.gameObject.activeSelf != desbloqueada)
                icone.gameObject.SetActive(desbloqueada);
        }
        else
        {
            if (!icone.gameObject.activeSelf) icone.gameObject.SetActive(true);
            if (!desbloqueada) SetAlpha(icone, alphaBloqueada);
        }
    }

    // O ícone cresce e volta ao normal quando é desbloqueado
    void Pop(Image icone, float ate)
    {
        if (icone == null) return;

        float resta = ate - Time.time;
        if (resta > 0f)
        {
            float k = 1f - resta / 0.4f;                 // 0 -> 1
            float escala = 1f + Mathf.Sin(k * Mathf.PI) * 0.4f;
            icone.rectTransform.localScale = Vector3.one * escala;
        }
        else
        {
            icone.rectTransform.localScale = Vector3.one;
        }
    }

    void SetAlpha(Image img, float a)
    {
        if (img == null) return;
        Color c = img.color;
        if (c.a == 0f) return; // ícone só com texto
        c.a = a;
        img.color = c;
    }

    // =====================================================================
    //  Sprites geradas por código
    // =====================================================================

    Sprite CriarSpriteCirculo(int tamanho)
    {
        Texture2D tex = NovaTextura(tamanho);
        float r = tamanho / 2f;
        for (int y = 0; y < tamanho; y++)
            for (int x = 0; x < tamanho; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d)));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), 100f);
    }

    Sprite CriarSpriteOrbe(int tamanho)
    {
        Texture2D tex = NovaTextura(tamanho);
        float r = tamanho / 2f;
        Vector2 brilho = new Vector2(r * 0.7f, r * 1.3f);
        for (int y = 0; y < tamanho; y++)
            for (int x = 0; x < tamanho; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                float d = Vector2.Distance(p, new Vector2(r, r)) / r;
                float a = Mathf.Clamp01((1f - d) * r * 0.5f);
                float luz = Mathf.Lerp(1f, 0.55f, d * d);
                float reflexo = Mathf.Clamp01(1f - Vector2.Distance(p, brilho) / (r * 0.35f));
                float v = Mathf.Clamp01(luz + reflexo * 0.6f);
                tex.SetPixel(x, y, new Color(v, v, v, a));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), 100f);
    }

    // Quadrado com cantos arredondados. "fatiado" = pode esticar sem deformar os cantos.
    Sprite CriarSpriteQuadradoRedondo(int tamanho, int raio, bool fatiado)
    {
        Texture2D tex = NovaTextura(tamanho);
        for (int y = 0; y < tamanho; y++)
            for (int x = 0; x < tamanho; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, raio, tamanho - raio);
                float cy = Mathf.Clamp(y + 0.5f, raio, tamanho - raio);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(raio - d)));
            }
        tex.Apply();

        Vector4 borda = fatiado ? new Vector4(raio, raio, raio, raio) : Vector4.zero;
        return Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, borda);
    }

    Texture2D NovaTextura(int tamanho)
    {
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        return tex;
    }
}