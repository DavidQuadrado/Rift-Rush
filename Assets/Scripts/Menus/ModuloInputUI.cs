// =====================================================================
//  SCRIPT ModuloInputUI
// =====================================================================

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

public static class ModuloInputUI
{

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Iniciar()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    static void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        Garantir();
    }

    public static void Garantir()
    {
        foreach (EventSystem es in Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))   // Include = também os inativos
        {
            // Já tem o módulo novo: não faz nada
            if (es.GetComponent<InputSystemUIInputModule>() != null)
                continue;

            // Apaga o módulo antigo (não podem estar os dois ao mesmo tempo)
            StandaloneInputModule antigo = es.GetComponent<StandaloneInputModule>();
            if (antigo != null)
                Object.DestroyImmediate(antigo);

            InputSystemUIInputModule novo = es.gameObject.AddComponent<InputSystemUIInputModule>();
            // Ações prontas do Input System para menus: teclado, rato e comando
            novo.AssignDefaultActions();
        }
    }
}
