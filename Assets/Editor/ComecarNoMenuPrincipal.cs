using UnityEditor;
using UnityEditor.SceneManagement;

// Faz o botão Play do Unity começar sempre na cena MainMenu, seja qual for a cena aberta.
// Liga/desliga em: Rift Rush > Play começa no Main Menu (desliga para testares um nível diretamente).
[InitializeOnLoad]
public static class ComecarNoMenuPrincipal
{
    const string MENU = "Rift Rush/Play começa no Main Menu";
    const string CHAVE = "RiftRush_PlayComecaNoMenu";
    const string CENA = "Assets/Scenes/MainMenu.unity";

    static ComecarNoMenuPrincipal()
    {
        EditorApplication.delayCall += Aplicar;
    }

    static bool Ligado
    {
        get => EditorPrefs.GetBool(CHAVE, true);
        set => EditorPrefs.SetBool(CHAVE, value);
    }

    [MenuItem(MENU)]
    static void Alternar()
    {
        Ligado = !Ligado;
        Aplicar();
    }

    [MenuItem(MENU, true)]
    static bool Validar()
    {
        Menu.SetChecked(MENU, Ligado);
        return true;
    }

    static void Aplicar()
    {
        EditorSceneManager.playModeStartScene = Ligado ? AssetDatabase.LoadAssetAtPath<SceneAsset>(CENA) : null;
    }
}
