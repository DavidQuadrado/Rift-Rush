using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Sabe qual foi o último dispositivo que o jogador usou (teclado/rato ou comando)
// e avisa os ícones (IconeInteracao) para trocarem a imagem da tecla.
// Não precisa de estar em nenhuma cena: cria-se sozinho quando o jogo começa.
public static class DispositivoAtual
{
    public enum Tipo { Teclado, Xbox, PlayStation, Switch }

    // Dispositivo em uso agora
    public static Tipo Atual { get; private set; } = Tipo.Teclado;
    public static bool UsaComando => Atual != Tipo.Teclado;

    // Chamado sempre que o jogador troca de dispositivo
    public static event Action AoMudar;

    // Zona morta dos analógicos (para um toque leve não trocar o ícone)
    const float ZONA_MORTA = 0.5f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        Atual = Tipo.Teclado;
        AoMudar = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Criar()
    {
        GameObject go = new GameObject("[DispositivoAtual]");
        go.hideFlags = HideFlags.HideInHierarchy;
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<Detetor>();
    }

    static void Definir(Tipo novo)
    {
        if (novo == Atual) return;
        Atual = novo;
        AoMudar?.Invoke();
    }

    // Descobre o tipo de comando pelo layout do Input System
    public static Tipo TipoDoComando(InputDevice d)
    {
        if (d == null) return Tipo.Xbox;
        string layout = d.layout;
        if (InputSystem.IsFirstLayoutBasedOnSecond(layout, "DualShockGamepad") ||
            Contem(d, "DualShock") || Contem(d, "DualSense") || Contem(d, "PlayStation"))
            return Tipo.PlayStation;
        if (InputSystem.IsFirstLayoutBasedOnSecond(layout, "SwitchProControllerHID") ||
            Contem(d, "Switch") || Contem(d, "Nintendo"))
            return Tipo.Switch;
        return Tipo.Xbox;   // Xbox e comandos genéricos
    }

    static bool Contem(InputDevice d, string texto)
    {
        return (d.layout != null && d.layout.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0) ||
               (d.description.product != null && d.description.product.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    // Objeto escondido que verifica, em cada frame, o que o jogador está a usar
    class Detetor : MonoBehaviour
    {
        void OnEnable()  { InputSystem.onDeviceChange += MudancaDispositivo; }
        void OnDisable() { InputSystem.onDeviceChange -= MudancaDispositivo; }

        void Update()
        {
            // Comando: qualquer botão ou analógico
            foreach (Gamepad g in Gamepad.all)
            {
                if (UsouComando(g))
                {
                    Definir(TipoDoComando(g));
                    return;
                }
            }

            // Teclado / rato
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

        // Se desligares o comando que estavas a usar, volta ao ícone do teclado
        static void MudancaDispositivo(InputDevice d, InputDeviceChange mudanca)
        {
            if (d is Gamepad && (mudanca == InputDeviceChange.Removed || mudanca == InputDeviceChange.Disconnected)
                && Gamepad.all.Count == 0)
                Definir(Tipo.Teclado);
        }
    }
}
