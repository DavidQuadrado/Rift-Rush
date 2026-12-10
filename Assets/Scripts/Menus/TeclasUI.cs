using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Mostra as imagens dos botões do comando dentro dos textos dos menus.
// Os caminhos das sprites estão logo abaixo, em "CAMINHOS DAS SPRITES".
// Botao("buttonSouth") devolve uma marca; Escrever(texto, ...) troca as marcas pelas imagens
// (cada imagem é um objeto Image posto em cima do texto, no sítio certo).
public static class TeclasUI
{
    public const char INICIO = '\u0001';
    public const char FIM = '\u0002';

    // ===== CAMINHOS DAS SPRITES =====
    // Caminho da imagem no projeto (com .png). Se a imagem tiver várias sprites
    // (Sprite Mode = Multiple), escreve o nome da sprite depois de "#".
    //   "Assets/Sprites/Botao_A.png"               -> imagem com uma só sprite
    //   "Assets/Sprites/IconesComando.png#xbox_a"  -> sprite "xbox_a" dentro da imagem
    const string ICONES = "Assets/Sprites/IconesComando.png#";

    // Xbox / genérico / Switch
    public static string caminhoA         = ICONES + "xbox_a";     // botão de baixo
    public static string caminhoB         = ICONES + "xbox_b";     // botão da direita
    public static string caminhoX         = ICONES + "xbox_x";     // botão da esquerda
    public static string caminhoY         = ICONES + "xbox_y";     // botão de cima
    // PlayStation (vazio "" = usa os de cima)
    public static string caminhoCruz      = ICONES + "ps_cross";
    public static string caminhoCirculo   = ICONES + "ps_circle";
    public static string caminhoQuadrado  = ICONES + "ps_square";
    public static string caminhoTriangulo = ICONES + "ps_triangle";
    // Outros
    public static string caminhoStart     = ICONES + "btn_menu";   // Start / Menu / Options
    public static string caminhoDPad      = ICONES + "dpad";       // setas do comando
    public static string caminhoAnalogico = ICONES + "lstick";     // analógico esquerdo
    // =================================

    // Todos os caminhos (usado para pôr as sprites na build do jogo)
    public static string[] TodosCaminhos()
    {
        return new[] { caminhoA, caminhoB, caminhoX, caminhoY, caminhoCruz, caminhoCirculo, caminhoQuadrado,
                       caminhoTriangulo, caminhoStart, caminhoDPad, caminhoAnalogico };
    }

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    // Chamado quando as sprites mudam (os menus voltam a escrever as teclas)
    public static event System.Action AoMudarSprites;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        cache.Clear();
        AoMudarSprites = null;
    }

    public static void AvisarMudanca()
    {
        cache.Clear();
        AoMudarSprites?.Invoke();
    }

    // Sprite de um botão do comando, ou null se não existir nesse caminho
    public static Sprite SpriteDe(string controlo)
    {
        if (string.IsNullOrEmpty(controlo)) return null;
        string caminho;
        bool ps = DispositivoAtual.Atual == DispositivoAtual.Tipo.PlayStation;
        switch (controlo.StartsWith("dpad") ? "dpad" : controlo)
        {
            case "buttonSouth": caminho = ps && caminhoCruz != ""      ? caminhoCruz      : caminhoA; break;
            case "buttonEast":  caminho = ps && caminhoCirculo != ""   ? caminhoCirculo   : caminhoB; break;
            case "buttonWest":  caminho = ps && caminhoQuadrado != ""  ? caminhoQuadrado  : caminhoX; break;
            case "buttonNorth": caminho = ps && caminhoTriangulo != "" ? caminhoTriangulo : caminhoY; break;
            case "start":       caminho = caminhoStart; break;
            case "dpad":        caminho = caminhoDPad; break;
            case "leftStick":   caminho = caminhoAnalogico; break;
            default: return null;
        }
        if (string.IsNullOrEmpty(caminho)) return null;

        Sprite s;
        if (!cache.TryGetValue(caminho, out s))
        {
            s = Carregar(caminho);
            cache[caminho] = s;   // guarda também quando não existe, para não procurar sempre
        }
        return s;
    }

    // No editor lê a sprite diretamente do caminho.
    // Na build do jogo, as sprites destes caminhos são guardadas sozinhas
    // (ver Assets/Editor/IncluirBotoesNaBuild.cs) e lidas daqui.
    static Sprite Carregar(string caminho)
    {
#if UNITY_EDITOR
        Sprite s = CarregarNoEditor(caminho);
        if (s == null)
            Debug.LogWarning("[TeclasUI] Não encontrei a sprite '" + caminho + "'. Aparece o nome do botão em texto.");
        return s;
#else
        SpritesDosCaminhos lista = Resources.Load<SpritesDosCaminhos>(SpritesDosCaminhos.NOME);
        return lista != null ? lista.Procurar(caminho) : null;
#endif
    }

#if UNITY_EDITOR
    // Lê a sprite do caminho ("imagem.png" ou "imagem.png#nome_da_sprite")
    public static Sprite CarregarNoEditor(string caminho)
    {
        int cardinal = caminho.IndexOf('#');
        string ficheiro = cardinal < 0 ? caminho : caminho.Substring(0, cardinal);
        string nome = cardinal < 0 ? null : caminho.Substring(cardinal + 1);

        Sprite s = LerSprite(ficheiro, nome);
        if (s != null) return s;

        // Não está nesse caminho (ex.: a imagem mudou de pasta): procura-a pelo nome do ficheiro
        string nomeFicheiro = System.IO.Path.GetFileName(ficheiro);
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets(System.IO.Path.GetFileNameWithoutExtension(ficheiro)))
        {
            string outro = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            if (System.IO.Path.GetFileName(outro) != nomeFicheiro) continue;
            s = LerSprite(outro, nome);
            if (s != null)
            {
                Debug.LogWarning("[TeclasUI] A imagem '" + nomeFicheiro + "' já não está em '" + ficheiro + "', mas encontrei-a em '" + outro + "'. Atualiza o caminho no script.");
                return s;
            }
        }
        return null;
    }

    static Sprite LerSprite(string ficheiro, string nome)
    {
        if (nome == null)
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(ficheiro);
        foreach (Object o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(ficheiro))
            if (o is Sprite sp && sp.name == nome)
                return sp;
        return null;
    }
#endif

    // Sprite do primeiro botão do comando ligado a uma ação (ex.: "Player/Interact")
    public static Sprite SpriteDaAcao(string nomeAcao)
    {
        InputAction acao = Controls.GetAction(nomeAcao);
        if (acao == null) return null;
        foreach (InputBinding b in acao.bindings)
        {
            string caminho = b.effectivePath;
            if (string.IsNullOrEmpty(caminho) || !caminho.StartsWith("<Gamepad>/")) continue;
            Sprite s = SpriteDe(caminho.Substring("<Gamepad>/".Length));
            if (s != null) return s;
        }
        return null;
    }

    // Botão do comando para pôr num texto: imagem (se houver) ou nome
    public static string Botao(string controlo)
    {
        if (SpriteDe(controlo) != null)
            return INICIO + controlo + FIM;
        return NomeTexto(controlo);
    }

    static string NomeTexto(string controlo)
    {
        DispositivoAtual.Tipo tipo = DispositivoAtual.Atual;
        bool ps = tipo == DispositivoAtual.Tipo.PlayStation;
        bool sw = tipo == DispositivoAtual.Tipo.Switch;
        switch (controlo)
        {
            case "buttonSouth": return ps ? "CROSS"    : sw ? "B" : "A";
            case "buttonEast":  return ps ? "CIRCLE"   : sw ? "A" : "B";
            case "buttonWest":  return ps ? "SQUARE"   : sw ? "Y" : "X";
            case "buttonNorth": return ps ? "TRIANGLE" : sw ? "X" : "Y";
            case "start":           return ps ? "OPTIONS" : sw ? "+" : "MENU";
            case "select":          return ps ? "SHARE"   : sw ? "-" : "VIEW";
            case "leftShoulder":    return ps ? "L1" : sw ? "L"  : "LB";
            case "rightShoulder":   return ps ? "R1" : sw ? "R"  : "RB";
            case "leftTrigger":     return ps ? "L2" : sw ? "ZL" : "LT";
            case "rightTrigger":    return ps ? "R2" : sw ? "ZR" : "RT";
            case "leftStickPress":  return ps ? "L3" : "LS";
            case "rightStickPress": return ps ? "R3" : "RS";
            case "leftStick":       return "L-Stick";
            case "rightStick":      return "R-Stick";
            default:
                if (controlo.StartsWith("dpad")) return "D-Pad";
                return controlo;
        }
    }

    // Escreve um texto que pode ter botões (marcas de Botao) e mostra as imagens
    public static void Escrever(TMP_Text t, string texto)
    {
        if (t == null) return;
        IconesNoTexto icones = t.GetComponent<IconesNoTexto>();
        if (icones == null)
        {
            if (texto.IndexOf(INICIO) < 0) { t.text = texto; return; }
            icones = t.gameObject.AddComponent<IconesNoTexto>();
        }
        icones.Definir(texto);
    }

    // Rodapé dos menus (Tecla navigate / Tecla select / Tecla back):
    // com o comando mostra o D-Pad, A e B; com o teclado volta a ↑↓, Enter e Esc.
    public static void AtualizarRodape(Transform raiz)
    {
        if (raiz == null) return;
        bool comando = DispositivoAtual.UsaComando;
        foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
        {
            string teclado, botao;
            if (t.name == "Tecla navigate")    { teclado = "↑↓"; botao = "dpad"; }
            else if (t.name == "Tecla select") { teclado = "Enter";        botao = "buttonSouth"; }
            else if (t.name == "Tecla back")   { teclado = "Esc";          botao = "buttonEast"; }
            else continue;

            TMP_Text texto = t.GetComponentInChildren<TMP_Text>(true);
            if (texto == null) continue;
            bool imagem = comando && SpriteDe(botao) != null;
            Escrever(texto, comando ? Botao(botao) : teclado);

            // com a imagem do botão, esconde a moldura da tecla
            Image moldura = t.GetComponent<Image>();
            if (moldura != null) moldura.enabled = !imagem;
        }
    }
}
