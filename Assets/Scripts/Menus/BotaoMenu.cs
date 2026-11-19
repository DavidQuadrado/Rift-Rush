using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Põe-se num Button dos menus.
// - Passar o rato por cima seleciona o botão (fica igual a escolher com as setas do teclado).
// - O texto fica branco quando está selecionado e azul-acinzentado quando não está.
// - Mostra a seta (opcional) só no botão selecionado.
[RequireComponent(typeof(Button))]
public class BotaoMenu : MonoBehaviour, IPointerEnterHandler
{
    public TMP_Text texto;
    [Tooltip("Seta ao lado do botão (opcional). Só aparece quando o botão está selecionado.")]
    public GameObject seta;
    public Color corNormal = new Color32(154, 163, 199, 255);     // #9AA3C7
    public Color corSelecionado = Color.white;

    Button botao;

    void Awake()
    {
        botao = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData dados)
    {
        if (botao.interactable && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    void Update()
    {
        bool selecionado = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        if (texto != null) texto.color = selecionado ? corSelecionado : corNormal;
        if (seta != null && seta.activeSelf != selecionado) seta.SetActive(selecionado);
    }

    void OnDisable()
    {
        if (seta != null) seta.SetActive(false);
    }
}
