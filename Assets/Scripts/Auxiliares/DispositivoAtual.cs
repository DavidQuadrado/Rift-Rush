// =====================================================================
//  SCRIPT Dispositivo Atual
// =====================================================================

using System;                    
using UnityEngine;
using UnityEngine.InputSystem;   

public static class DispositivoAtual
{
    // =========================== Variáveis ===========================

    public enum Tipo { Teclado, Xbox, PlayStation, Switch }
    public static Tipo Atual { get; private set; } = Tipo.Teclado;
    public static bool UsaComando => Atual != Tipo.Teclado; 
    public static event Action AoMudar;
    const float ZONA_MORTA = 0.5f; // apenas nos comandos

    // =========================== Start do Jogo ===========================

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        Atual = Tipo.Teclado;
        AoMudar = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] // corre antes de tudo acontecer
    static void Criar()
    {
        GameObject go = new GameObject("[DispositivoAtual]");
        go.hideFlags = HideFlags.HideInHierarchy;   
        UnityEngine.Object.DontDestroyOnLoad(go);   
        go.AddComponent<Detetor>();                
    }

    // =========================== Funções ===========================

    static void Definir(Tipo novo) // altera dispositivo
    {
        if (novo == Atual) return;
        Atual = novo;
        AoMudar?.Invoke();   // se e só se houver algum dispositivo
    }

    public static Tipo TipoDoComando(InputDevice d)
    {
        if (d == null) return Tipo.Xbox;
        string layout = d.layout;

        // PlayStation:
        if (InputSystem.IsFirstLayoutBasedOnSecond(layout, "DualShockGamepad") ||
            Contem(d, "DualShock") || Contem(d, "DualSense") || Contem(d, "PlayStation"))
            return Tipo.PlayStation;

        // Nintendo Switch:
        if (InputSystem.IsFirstLayoutBasedOnSecond(layout, "SwitchProControllerHID") ||
            Contem(d, "Switch") || Contem(d, "Nintendo"))
            return Tipo.Switch;

        return Tipo.Xbox; 
    }

    static bool Contem(InputDevice d, string texto)
    {
        return (d.layout != null && d.layout.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0) ||
               (d.description.product != null && d.description.product.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    // =========================== Detetor ===========================
    class Detetor : MonoBehaviour
    {
        // Inscreve-se para saber quando um comando é ligado/desligado
        void OnEnable()  { InputSystem.onDeviceChange += MudancaDispositivo; }
        void OnDisable() { InputSystem.onDeviceChange -= MudancaDispositivo; }

        void Update()
        {
            foreach (Gamepad g in Gamepad.all)
            {
                if (UsouComando(g))
                {
                    Definir(TipoDoComando(g));
                    return;
                }
            }

            Keyboard k = Keyboard.current;
            if (k != null && k.anyKey.wasPressedThisFrame) { Definir(Tipo.Teclado); return; }

            Mouse m = Mouse.current;
            if (m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame ||
                              m.delta.ReadValue().sqrMagnitude > 25f))
                Definir(Tipo.Teclado);
        }

        static bool UsouComando(Gamepad g)
        {
            if (g.leftStick.ReadValue().magnitude > ZONA_MORTA) return true;
            if (g.rightStick.ReadValue().magnitude > ZONA_MORTA) return true;

            foreach (InputControl c in g.allControls)
            {
                if (c is UnityEngine.InputSystem.Controls.ButtonControl b && !b.synthetic && b.wasPressedThisFrame)
                    return true;
            }
            return false;
        }

        static void MudancaDispositivo(InputDevice d, InputDeviceChange mudanca)
        {
            if (d is Gamepad && (mudanca == InputDeviceChange.Removed || mudanca == InputDeviceChange.Disconnected)
                && Gamepad.all.Count == 0)
                Definir(Tipo.Teclado);
        }
    }
}