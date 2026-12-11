// =====================================================================
//  SCRIPT MenuNiveis
//  Menu de seleção de níveis (aparece no Menu Inicial quando se carrega em START).
//  É criado sozinho pelo MenuPrincipal: copia o botão START para fazer um botão por nível.
//   - Nível bloqueado (o anterior ainda não foi superado): cinzento, com cadeado, não dá para escolher.
//   - Nível superado: mostra os 3 triângulos (amarelos = conseguidos), como no ecrã de vitória.
//   - BACK ou Esc / Button East volta ao ecrã do START.
//  Os níveis e o progresso vêm do script Niveis.
// =====================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuNiveis : MonoBehaviour
{
    // ===== CAMINHOS DAS SPRITES =====
    public const string CAMINHO_CADEADO        = "Assets/Sprites/UI/icone_cadeado_96.png";
    public const string CAMINHO_TRIANGULO_CHEIO = "Assets/Sprites/UI/VitoriaMorte_UI/Vitoria/classificacao_triangulo_cheia_96.png";
    public const string CAMINHO_TRIANGULO_VAZIO = "Assets/Sprites/UI/VitoriaMorte_UI/Vitoria/classificacao_triangulo_vazia_96.png";

    // Usado por Assets/Editor/IncluirBotoesNaBuild.cs para estas sprites irem para a build
    public static string[] TodosCaminhos()
    {
        return new[] { CAMINHO_CADEADO, CAMINHO_TRIANGULO_CHEIO, CAMINHO_TRIANGULO_VAZIO };
    }

    // ===== ASPETO =====
    // (posições Y a contar do topo do "Conteudo"; negativo = para baixo)
    const float Y_TITULO = -420f;
    const float Y_PRIMEIRO = -470f;
    const float ALTURA_BOTAO = 70f;
    const float ESPACO = 10f;
    const float LARGURA_BOTAO = 630f;
    const float TAMANHO_TEXTO = 34f;
    const float TAMANHO_TRIANGULO = 34f;
    const float TAMANHO_CADEADO = 40f;
    static readonly Color COR_BLOQUEADO_FUNDO = new Color(0.45f, 0.45f, 0.5f, 0.6f);
    static readonly Color COR_BLOQUEADO_TEXTO = new Color32(95, 100, 125, 255);

    // =========================== Variáveis ===========================

    // true enquanto o menu de níveis está aberto (o MenuPrincipal lê isto)
    public bool Aberto { get; private set; }

    Button botaoStart;
    TMP_Text textoDica;
    RectTransform raiz;
    Button botaoBack;
    readonly List<Button> botoesNiveis = new List<Button>();
    readonly List<GameObject> escondidosAoAbrir = new List<GameObject>();

    // =========================== Funções ===========================

    // Chamado pelo MenuPrincipal logo a seguir a criar este componente
    public void Construir(Button start, TMP_Text dica)
    {
        botaoStart = start;
        textoDica = dica;
        if (botaoStart == null) return;

        // Ao abrir este menu, o START e a dica ficam escondidos
        escondidosAoAbrir.Add(botaoStart.gameObject);
        if (textoDica != null) escondidosAoAbrir.Add(textoDica.gameObject);

        // Contentor com as mesmas âncoras do START (topo-centro do "Conteudo")
        GameObject go = new GameObject("Menu Niveis", typeof(RectTransform));
        raiz = (RectTransform)go.transform;
        raiz.SetParent(botaoStart.transform.parent, false);
        raiz.anchorMin = raiz.anchorMax = new Vector2(0.5f, 1f);
        raiz.pivot = new Vector2(0.5f, 1f);
        raiz.anchoredPosition = Vector2.zero;
        raiz.sizeDelta = Vector2.zero;

        // Título "SELECT LEVEL" (cópia da dica, mesmo tipo de letra)
        if (textoDica != null)
        {
            TMP_Text titulo = Instantiate(textoDica, raiz);
            titulo.name = "Titulo Niveis";
            // a dica pode ter imagens de botões do comando; o título não precisa delas
            IconesNoTexto icones = titulo.GetComponent<IconesNoTexto>();
            if (icones != null) Destroy(icones);
            foreach (Transform filho in titulo.transform) Destroy(filho.gameObject);
            Posicionar(titulo.rectTransform, Y_TITULO, new Vector2(800f, 40f));
            titulo.text = "SELECT LEVEL";
        }

        // Carrega as imagens uma vez e cria um botão por nível
        Sprite cadeado = CarregarSprite(CAMINHO_CADEADO);
        Sprite trianguloCheio = CarregarSprite(CAMINHO_TRIANGULO_CHEIO);
        Sprite trianguloVazio = CarregarSprite(CAMINHO_TRIANGULO_VAZIO);

        for (int i = 0; i < Niveis.Total; i++)
            botoesNiveis.Add(CriarBotaoNivel(i, cadeado, trianguloCheio, trianguloVazio));

        // BACK
        float yBack = Y_PRIMEIRO - Niveis.Total * (ALTURA_BOTAO + ESPACO) - 15f;   // BACK logo por baixo do último nível
        botaoBack = CriarBotao("Botao Back Niveis", "BACK", yBack, new Vector2(420f, 64f), 30f);
        botaoBack.onClick.AddListener(Fechar);

        LigarNavegacao();
        raiz.gameObject.SetActive(false);
    }

    // Cria o botão de um nível: bloqueado (cadeado) ou desbloqueado, e com os triângulos se já foi superado
    Button CriarBotaoNivel(int indice, Sprite cadeado, Sprite cheio, Sprite vazio)
    {
        float y = Y_PRIMEIRO - indice * (ALTURA_BOTAO + ESPACO);
        Button b = CriarBotao("Botao Nivel " + (indice + 1), "LEVEL " + (indice + 1), y,
                              new Vector2(LARGURA_BOTAO, ALTURA_BOTAO), TAMANHO_TEXTO);

        bool desbloqueado = Niveis.Desbloqueado(indice);
        int triangulos = Niveis.Triangulos(indice);

        if (desbloqueado)
        {
            // guarda o índice para usar quando o botão for clicado
            int n = indice;
            b.onClick.AddListener(() => Jogar(n));
        }
        else
        {
            // Bloqueado: cinzento, com cadeado e sem poder ser escolhido
            b.interactable = false;
            Image fundo = b.targetGraphic as Image;
            if (fundo != null) fundo.color = COR_BLOQUEADO_FUNDO;
            BotaoMenu bm = b.GetComponent<BotaoMenu>();
            if (bm != null) bm.corNormal = COR_BLOQUEADO_TEXTO;
            TMP_Text t = b.GetComponentInChildren<TMP_Text>(true);
            if (t != null) t.color = COR_BLOQUEADO_TEXTO;

            if (cadeado != null)
            {
                Image img = CriarImagem(b.transform, "Cadeado", cadeado, TAMANHO_CADEADO);
                RectTransform rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
                rt.pivot = new Vector2(0f, 0.5f);
                rt.anchoredPosition = new Vector2(28f, 0f);   // cadeado encostado à esquerda do botão
            }
        }

        // Superado: 3 triângulos à direita (amarelos = conseguidos)
        if (triangulos > 0 && cheio != null)
        {
            for (int k = 0; k < 3; k++)
            {
                Image img = CriarImagem(b.transform, "Triangulo " + (k + 1), k < triangulos ? cheio : (vazio != null ? vazio : cheio), TAMANHO_TRIANGULO);
                if (k >= triangulos && vazio == null) img.color = new Color(1f, 1f, 1f, 0.25f);
                RectTransform rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(1f, 0.5f);
                rt.pivot = new Vector2(1f, 0.5f);
                rt.anchoredPosition = new Vector2(-24f - (2 - k) * (TAMANHO_TRIANGULO + 6f), 0f);   // triângulos alinhados à direita, lado a lado
            }
        }

        return b;
    }

    // Copia o botão START (mesmo fundo, troca de sprites ao selecionar, som e cor do texto)
    Button CriarBotao(string nome, string texto, float y, Vector2 tamanho, float tamanhoTexto)
    {
        Button b = Instantiate(botaoStart, raiz);
        b.name = nome;
        b.gameObject.SetActive(true);
        // (o som do clique já é posto pelo BotaoMenu da cópia; o Comecar do START não é copiado)
        Posicionar((RectTransform)b.transform, y, tamanho);

        TMP_Text t = b.GetComponentInChildren<TMP_Text>(true);
        if (t != null)
        {
            t.text = texto;
            t.fontSize = tamanhoTexto;
        }
        return b;
    }

    // Prende ao topo-centro, na altura y, com este tamanho
    static void Posicionar(RectTransform rt, float y, Vector2 tamanho)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = tamanho;
    }

    // Cria uma imagem pequena (cadeado/triângulo) dentro de um botão
    static Image CriarImagem(Transform pai, string nome, Sprite sprite, float tamanho)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        ((RectTransform)go.transform).sizeDelta = new Vector2(tamanho, tamanho);
        return img;
    }

    // Setas cima/baixo passam pelos níveis desbloqueados e pelo BACK
    void LigarNavegacao()
    {
        List<Selectable> ordem = new List<Selectable>();
        foreach (Button b in botoesNiveis)
            if (b.interactable) ordem.Add(b);
        ordem.Add(botaoBack);

        // Navegação explícita: cada botão sabe qual é o de cima e o de baixo (os bloqueados são saltados)
        for (int i = 0; i < ordem.Count; i++)
        {
            Navigation nav = new Navigation { mode = Navigation.Mode.Explicit };
            nav.selectOnUp = i > 0 ? ordem[i - 1] : null;
            nav.selectOnDown = i < ordem.Count - 1 ? ordem[i + 1] : null;
            ordem[i].navigation = nav;
        }
    }

    // Abre o menu de níveis (esconde o START e a dica)
    public void Abrir(bool comSom = true)
    {
        if (raiz == null || Aberto) return;
        Aberto = true;
        if (comSom) Sons.TocarUI(Sons.MENU_START, 5);
        foreach (GameObject g in escondidosAoAbrir) if (g != null) g.SetActive(false);
        raiz.gameObject.SetActive(true);
        Selecionar(PrimeiroASelecionar());
    }

    // BACK / Esc: fecha e volta ao START
    public void Fechar()
    {
        if (!Aberto) return;
        Aberto = false;
        Sons.TocarUI(Sons.MENU_VOLTAR, 3);
        raiz.gameObject.SetActive(false);
        foreach (GameObject g in escondidosAoAbrir) if (g != null) g.SetActive(true);
        Selecionar(botaoStart);
    }

    // Seleciona o nível que falta fazer (o último desbloqueado)
    Selectable PrimeiroASelecionar()
    {
        for (int i = botoesNiveis.Count - 1; i >= 0; i--)
            if (botoesNiveis[i].interactable) return botoesNiveis[i];
        return botaoBack;
    }

    // Clique num nível desbloqueado: abre-o
    void Jogar(int indice)
    {
        Sons.TocarUI(Sons.MENU_START, 5);
        Niveis.Abrir(indice);
    }

    // =========================== Eventos ===========================

    void Update()
    {
        if (!Aberto) return;

        // Esc / Button East volta atrás (se o painel das definições não estiver aberto)
        Definicoes definicoes = FindDefinicoesAbertas();
        if (definicoes == null && Definicoes.FrameFechado != Time.frameCount && Controls.WasPressed(Controls.CANCEL))   // (o Esc que fechou as definições neste frame não fecha também este menu)
        {
            Fechar();
            return;
        }

        // Se nada estiver selecionado (ex.: clicou-se no vazio), as setas voltam a funcionar
        if (definicoes == null && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null &&
            Controls.ReadVector(Controls.NAVIGATE) != Vector2.zero)
            Selecionar(PrimeiroASelecionar());
    }

    // Devolve o painel de definições se estiver aberto, senão null
    static Definicoes FindDefinicoesAbertas()
    {
        Definicoes d = FindFirstObjectByType<Definicoes>();   // só encontra objetos ativos
        return d != null && d.gameObject.activeInHierarchy ? d : null;
    }

    // Seleciona um botão (para as setas/comando funcionarem a partir dele)
    static void Selecionar(Selectable s)
    {
        if (s != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(s.gameObject);
    }

    // No editor lê a sprite do caminho; na build lê da lista criada por IncluirBotoesNaBuild
    static Sprite CarregarSprite(string caminho)
    {
#if UNITY_EDITOR
        Sprite s = TeclasUI.CarregarNoEditor(caminho);
        if (s == null)
            Debug.LogWarning("[MenuNiveis] Não encontrei a sprite '" + caminho + "'.");
        return s;
#else
        SpritesDosCaminhos lista = Resources.Load<SpritesDosCaminhos>(SpritesDosCaminhos.NOME);
        return lista != null ? lista.Procurar(caminho) : null;
#endif
    }
}
