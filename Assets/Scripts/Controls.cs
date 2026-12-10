// =====================================================================
//  SCRIPT Controls
// =====================================================================

using UnityEngine;
using UnityEngine.InputSystem;      

public static class Controls
{
    public const string MOVE     = "Player/Move";  
    public const string JUMP     = "Player/Jump";  
    public const string DASH     = "Player/Dash";
    public const string INTERACT = "Player/Interact";
    public const string PAUSE    = "Player/Pause";
    public const string NAVIGATE = "UI/Navigate"; 
    public const string CANCEL   = "UI/Cancel";

    // =========================== Funções ===========================

    public static InputAction GetAction(string actionName) 
    {
        if (string.IsNullOrEmpty(actionName) || InputSystem.actions == null)
            return null;

        InputAction action = InputSystem.actions.FindAction(actionName, false);
        if (action == null)
            return null;

        if (!action.enabled)
            action.Enable();
        return action;
    }

    public static bool WasPressed(string actionName) // Tecla pressionada 
    {
        InputAction action = GetAction(actionName);
        return action != null && action.WasPressedThisFrame();
    }

    public static Vector2 ReadVector(string actionName) // Retorna o valor do input como Vector2 para saber a direção
    {
        InputAction action = GetAction(actionName);
        return action != null ? action.ReadValue<Vector2>() : Vector2.zero;
    }

    public static string KeyName(string actionName) // Retorna o nome da tecla 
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