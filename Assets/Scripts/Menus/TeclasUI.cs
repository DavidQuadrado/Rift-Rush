// =====================================================================
//  SCRIPT TeclasUI
// =====================================================================

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public static class TeclasUI
{

    public const char INICIO = '\u0001';
    public const char FIM = '\u0002';

    // =========================== CAMINHOS DAS SPRITES ===========================

    const string ICONES = "Assets/Sprites/IconesComando.png#";

    // Xbox / genérico / Switch
    public static string caminhoA         = ICONES + "xbox_a";     // botão baixo
    public static string caminhoB         = ICONES + "xbox_b";     // botão dir
    public static string caminhoX         = ICONES + "xbox_x";     // botão esq
    public static string caminhoY         = ICONES + "xbox_y";     // botão cima

    // PlayStation
    public static string caminhoCruz      = ICONES + "ps_cross";
    public static string caminhoCirculo   = ICONES + "ps_circle";
    public static string caminhoQuadrado  = ICONES + "ps_square";
    public static string caminhoTriangulo = ICONES + "ps_triangle";
    // Outros
    public static string caminhoStart     = ICONES + "btn_menu";   // Start / Menu / Options
    public static string caminhoDPad      = ICONES + "dpad";       // setas do comando
    public static string caminhoAnalogico = ICONES + "lstick";     // analógico esquerdo

    // =========================== Funções ===========================

    public static string[] TodosCaminhos()
    {
        return new[] { caminhoA, caminhoB, caminhoX, caminhoY, caminhoCruz, caminhoCirculo, caminhoQuadrado,
                       caminhoTriangulo, caminhoStart, caminhoDPad, caminhoAnalogico };
    }

    // =========================== Variáveis ===========================

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static event System.Action AoMudarSprites;

    // =========================== Funções ===========================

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
    public static Sprite SpriteDe(string controlo)
    {
        if (string.IsNullOrEmpty(controlo)) return null;
        string caminho;
        bool ps = DispositivoAtual.Atual == DispositivoAtual.Tipo.PlayStation;
        switch (controlo.StartsWith("dpad") ? "dpad" : controlo)
        {
            case "buttonSouth": caminho = ps && caminhoCruz != ""      ? caminhoCruz      : caminhoA; break;   // baixo: A / ✕
            case "buttonEast":  caminho = ps && caminhoCirculo != ""   ? caminhoCirculo   : caminhoB; break;   // direita: B / ○
            case "buttonWest":  caminho = ps && caminhoQuadrado != ""  ? caminhoQuadrado  : caminhoX; break;   // esquerda: X / □
            case "buttonNorth": caminho = ps && caminhoTriangulo != "" ? caminhoTriangulo : caminhoY; break;   // cima: Y / △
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
            cache[caminho] = s;
        }
        return s;
    }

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
    public static Sprite CarregarNoEditor(string caminho)
    {
        int cardinal = caminho.IndexOf('#');
        string ficheiro = cardinal < 0 ? caminho : caminho.Substring(0, cardinal);
        string nome = cardinal < 0 ? null : caminho.Substring(cardinal + 1);

        Sprite s = LerSprite(ficheiro, nome);
        if (s != null) return s;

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

            Image moldura = t.GetComponent<Image>();
            if (moldura != null) moldura.enabled = !imagem;
        }
    }
}
