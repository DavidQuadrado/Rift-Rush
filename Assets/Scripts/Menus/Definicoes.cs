// =====================================================================
//  SCRIPT Definicoes
// =====================================================================

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Definicoes : MonoBehaviour
{
    // =========================== Variáveis ===========================

    const string CHAVE_VOLUME = "rr_volume";
    const string CHAVE_SOM = "rr_som";

    [Header("Controlos (preenchidos pelo construtor dos menus)")]
    public Slider sliderVolume;
    public Toggle toggleSom;
    public Toggle toggleEcraInteiro;
    public Button botaoVoltar;
    [Tooltip("Ação do Input System para fechar o painel (Esc / Button East)")]
    public string acaoVoltar = Controls.CANCEL;

    public static event Action AoMudarSom;

  
    Action aoFechar;

    public static int FrameFechado { get; private set; } = -1;
    public static float Volume => PlayerPrefs.GetFloat(CHAVE_VOLUME, 1f);
    public static bool SomLigado => PlayerPrefs.GetInt(CHAVE_SOM, 1) == 1;

    // =========================== Funções (static: usam-se sem painel aberto) ===========================

    // Quando o jogo arranca, aplica logo o volume gravado
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AplicarAoArrancar()
    {
        Aplicar();
    }

    public static void Aplicar()
    {
        AudioListener.volume = SomLigado ? Volume : 0f;
    }

    public static void DefinirSom(bool ligado)
    {
        PlayerPrefs.SetInt(CHAVE_SOM, ligado ? 1 : 0);
        PlayerPrefs.Save();
        Aplicar();
        AoMudarSom?.Invoke();
    }

    public static void DefinirVolume(float v)
    {
        PlayerPrefs.SetFloat(CHAVE_VOLUME, Mathf.Clamp01(v));
        PlayerPrefs.Save();
        Aplicar();
    }

    // =========================== Eventos ===========================

    void Awake()
    {
        if (sliderVolume != null) sliderVolume.onValueChanged.AddListener(DefinirVolume);
        if (toggleSom != null) toggleSom.onValueChanged.AddListener(DefinirSom);
        if (toggleEcraInteiro != null) toggleEcraInteiro.onValueChanged.AddListener(v => Screen.fullScreen = v);
        if (botaoVoltar != null) botaoVoltar.onClick.AddListener(Fechar);
    }


    void OnEnable()
    {
        if (sliderVolume != null) sliderVolume.SetValueWithoutNotify(Volume);
        if (toggleSom != null) toggleSom.SetIsOnWithoutNotify(SomLigado);
        if (toggleEcraInteiro != null) toggleEcraInteiro.SetIsOnWithoutNotify(Screen.fullScreen);
        if (EventSystem.current != null && sliderVolume != null)
            EventSystem.current.SetSelectedGameObject(sliderVolume.gameObject);
    }

    void Update()
    {
        if (Controls.WasPressed(acaoVoltar))
            Fechar();
    }

    public void Abrir(Action quandoFechar)
    {
        aoFechar = quandoFechar;
        gameObject.SetActive(true);
    }

    public void Fechar()
    {
        if (!gameObject.activeSelf) return;
        Sons.TocarUI(Sons.MENU_VOLTAR, 3);
        gameObject.SetActive(false);
        FrameFechado = Time.frameCount;
        Action a = aoFechar;
        aoFechar = null;
        a?.Invoke();
    }
}
