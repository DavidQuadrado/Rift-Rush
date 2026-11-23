using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Ajudante para ler as ações do Input System a partir de qualquer script.
// As ações vêm das Project-wide Actions (Project Settings > Input System Package),
// ou seja, do asset InputSystem_Actions. Usa nomes como "Player/Interact" ou "UI/Cancel".
public static class Controls
{
    // Ações usadas no jogo (muda aqui se mudares os nomes no asset)
    public const string MOVE     = "Player/Move";
    public const string JUMP     = "Player/Jump";
    public const string DASH     = "Player/Dash";
    public const string INTERACT = "Player/Interact";
    public const string PAUSE    = "Player/Pause";
    public const string NAVIGATE = "UI/Navigate";
    public const string CANCEL   = "UI/Cancel";

    static readonly HashSet<string> warned = new HashSet<string>();

    // Devolve a ação (já ligada) ou null se não existir
    public static InputAction GetAction(string actionName)
    {
        if (string.IsNullOrEmpty(actionName) || InputSystem.actions == null)
            return null;

        InputAction action = InputSystem.actions.FindAction(actionName, false);
        if (action == null)
        {
            if (warned.Add(actionName))
                Debug.LogWarning("[Controls] Não existe a ação '" + actionName + "' nas Project-wide Actions (InputSystem_Actions).");
            return null;
        }

        if (!action.enabled)
            action.Enable();
        return action;
    }

    // true no frame em que o botão da ação foi carregado
    public static bool WasPressed(string actionName)
    {
        InputAction action = GetAction(actionName);
        return action != null && action.WasPressedThisFrame();
    }

    // Valor Vector2 da ação (ex.: movimento / navegação)
    public static Vector2 ReadVector(string actionName)
    {
        InputAction action = GetAction(actionName);
        return action != null ? action.ReadValue<Vector2>() : Vector2.zero;
    }

    // Nome da tecla de teclado ligada à ação (ex.: "E"), para mensagens
    public static string KeyName(string actionName)
    {
        InputAction action = GetAction(actionName);
        if (action == null)
            return "?";

        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (action.bindings[i].effectivePath.StartsWith("<Keyboard>"))
                return action.GetBindingDisplayString(i);
        }
        return action.GetBindingDisplayString();
    }
}
