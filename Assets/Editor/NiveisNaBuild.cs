using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Garante que as cenas dos níveis (Niveis.CENAS) estão nas Build Settings, logo a seguir ao MainMenu.
// Sem isto o SceneManager.LoadScene não as encontra. Corre sozinho quando o Unity abre / recompila.
[InitializeOnLoad]
public static class NiveisNaBuild
{
    const string PASTA_CENAS = "Assets/Scenes/";
    const string MENU_PRINCIPAL = PASTA_CENAS + "MainMenu.unity";

    static NiveisNaBuild()
    {
        EditorApplication.delayCall += Atualizar;
    }

    static void Atualizar()
    {
        List<EditorBuildSettingsScene> cenas = EditorBuildSettings.scenes.ToList();
        bool mudou = false;

        // MainMenu sempre em primeiro
        int iMenu = cenas.FindIndex(c => c.path == MENU_PRINCIPAL);
        if (iMenu < 0 && System.IO.File.Exists(MENU_PRINCIPAL))
        {
            cenas.Insert(0, new EditorBuildSettingsScene(MENU_PRINCIPAL, true));
            mudou = true;
        }

        int posicao = Mathf.Max(0, cenas.FindIndex(c => c.path == MENU_PRINCIPAL)) + 1;
        foreach (string nome in Niveis.CENAS)
        {
            string caminho = PASTA_CENAS + nome + ".unity";
            if (!System.IO.File.Exists(caminho))
            {
                Debug.LogWarning("[NiveisNaBuild] Não existe a cena '" + caminho + "' (ver Niveis.CENAS).");
                continue;
            }
            int i = cenas.FindIndex(c => c.path == caminho);
            if (i < 0)
            {
                cenas.Insert(Mathf.Min(posicao, cenas.Count), new EditorBuildSettingsScene(caminho, true));
                mudou = true;
            }
            else if (!cenas[i].enabled)
            {
                cenas[i].enabled = true;
                mudou = true;
            }
            posicao = cenas.FindIndex(c => c.path == caminho) + 1;
        }

        if (mudou)
        {
            EditorBuildSettings.scenes = cenas.ToArray();
            Debug.Log("[NiveisNaBuild] Níveis acrescentados às Build Settings.");
        }
    }
}
