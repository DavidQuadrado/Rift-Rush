using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Antes de fazer a build do jogo, guarda as sprites dos caminhos de TeclasUI
// (botões do comando) para elas também aparecerem no jogo exportado.
// Depois da build apaga o ficheiro temporário. Não precisas de fazer nada.
public class IncluirBotoesNaBuild : IPreprocessBuildWithReport, IPostprocessBuildWithReport
{
    const string PASTA = "Assets/Resources";
    const string FICHEIRO = PASTA + "/" + SpritesDosCaminhos.NOME + ".asset";
    static bool criouPasta;

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        criouPasta = !AssetDatabase.IsValidFolder(PASTA);
        if (criouPasta) AssetDatabase.CreateFolder("Assets", "Resources");

        SpritesDosCaminhos lista = ScriptableObject.CreateInstance<SpritesDosCaminhos>();
        foreach (string caminho in TeclasUI.TodosCaminhos())
        {
            if (string.IsNullOrEmpty(caminho)) continue;
            Sprite s = TeclasUI.CarregarNoEditor(caminho);
            if (s == null) continue;
            lista.caminhos.Add(caminho);
            lista.sprites.Add(s);
        }
        AssetDatabase.CreateAsset(lista, FICHEIRO);
        AssetDatabase.SaveAssets();
    }

    public void OnPostprocessBuild(BuildReport report)
    {
        AssetDatabase.DeleteAsset(FICHEIRO);
        if (criouPasta) AssetDatabase.DeleteAsset(PASTA);
        AssetDatabase.SaveAssets();
    }
}
