using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

// Faz os menus funcionarem com o COMANDO (e continuarem a funcionar com teclado e rato).
// O EventSystem das cenas usa o "Standalone Input Module", que é do sistema de input antigo
// e não lê bem o comando. Este script troca-o sozinho, em todas as cenas, pelo
// "Input System UI Input Module" (do Input System novo):
//   analógico esquerdo / D-Pad = mexer no menu, A = escolher, B = voltar.
// Não precisa de estar em nenhuma cena.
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

    // Troca o módulo em todos os EventSystems que existirem agora
    public static void Garantir()
    {
        foreach (EventSystem es in Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (es.GetComponent<InputSystemUIInputModule>() != null)
                continue;

            StandaloneInputModule antigo = es.GetComponent<StandaloneInputModule>();
            if (antigo != null)
                Object.DestroyImmediate(antigo);

            InputSystemUIInputModule novo = es.gameObject.AddComponent<InputSystemUIInputModule>();
            // Ações prontas do Input System para menus: teclado, rato e comando
            novo.AssignDefaultActions();
        }
    }
}
