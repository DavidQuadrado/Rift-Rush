// =====================================================================
//  SCRIPT BotaoMenu
// =====================================================================

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class BotaoMenu : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    // =========================== Variáveis ===========================
    static int ultimoFrameSelecionado = -10;

    public TMP_Text texto;
    [Tooltip("Seta ao lado do botão (opcional). Só aparece quando o botão está selecionado.")]
    public GameObject seta;
    public Color corNormal = new Color32(154, 163, 199, 255);     // #9AA3C7
    public Color corSelecionado = Color.white;

    // Componente Button deste objeto
    Button botao;

    // =========================== Eventos ===========================

    void Awake()
    {
        botao = GetComponent<Button>();
        // Som de escolher sempre que o botão é carregado (prioridade 1)
        botao.onClick.AddListener(() => Sons.TocarUI(Sons.MENU_SELECIONAR, 1));
    }

    public void OnSelect(BaseEventData dados)
    {
        if (Time.frameCount - ultimoFrameSelecionado <= 2)
            Sons.TocarUI(Sons.MENU_MOVER, 0);
    }

    public void OnPointerEnter(PointerEventData dados)
    {
        if (botao.interactable && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    void Update()
    {
        bool selecionado = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        if (selecionado) ultimoFrameSelecionado = Time.frameCount;
        if (texto != null) texto.color = selecionado ? corSelecionado : corNormal;
        if (seta != null && seta.activeSelf != selecionado) seta.SetActive(selecionado);
    }

    void OnDisable() // fecha menu
    {
        if (seta != null) seta.SetActive(false);
    }
}
