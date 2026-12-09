using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Antes de fazer a build do jogo, guarda as sprites dos caminhos de TeclasUI (botões do comando)
// e os sons dos caminhos de Sons, para também existirem no jogo exportado.
// Depois da build apaga os ficheiros temporários. Não precisas de fazer nada.
public class IncluirBotoesNaBuild : IPreprocessBuildWithReport, IPostprocessBuildWithReport
{
    const string PASTA = "Assets/Resources";
    const string FICHEIRO_SPRITES = PASTA + "/" + SpritesDosCaminhos.NOME + ".asset";
    const string FICHEIRO_SONS = PASTA + "/" + SonsDosCaminhos.NOME + ".asset";
    static bool criouPasta;

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        criouPasta = !AssetDatabase.IsValidFolder(PASTA);
        if (criouPasta) AssetDatabase.CreateFolder("Assets", "Resources");

        SpritesDosCaminhos sprites = ScriptableObject.CreateInstance<SpritesDosCaminhos>();
        foreach (string caminho in TeclasUI.TodosCaminhos().Concat(MenuNiveis.TodosCaminhos()).Concat(HUD.TodosCaminhos()).Concat(LaserFollow.TodosCaminhos()))
        {
            if (string.IsNullOrEmpty(caminho)) continue;
            Sprite s = TeclasUI.CarregarNoEditor(caminho);
            if (s == null) continue;
            sprites.caminhos.Add(caminho);
            sprites.sprites.Add(s);
        }
        AssetDatabase.CreateAsset(sprites, FICHEIRO_SPRITES);

        SonsDosCaminhos sons = ScriptableObject.CreateInstance<SonsDosCaminhos>();
        foreach (string caminho in Sons.Todos())
        {
            if (string.IsNullOrEmpty(caminho)) continue;
            AudioClip c = AssetDatabase.LoadAssetAtPath<AudioClip>(caminho);
            if (c == null) continue;
            sons.caminhos.Add(caminho);
            sons.sons.Add(c);
        }
        AssetDatabase.CreateAsset(sons, FICHEIRO_SONS);
        AssetDatabase.SaveAssets();
    }

    public void OnPostprocessBuild(BuildReport report)
    {
        AssetDatabase.DeleteAsset(FICHEIRO_SPRITES);
        AssetDatabase.DeleteAsset(FICHEIRO_SONS);
        if (criouPasta) AssetDatabase.DeleteAsset(PASTA);
        AssetDatabase.SaveAssets();
    }
}
