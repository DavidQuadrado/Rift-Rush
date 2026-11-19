using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Passar o rato por cima seleciona este botão (fica igual a escolhê-lo com o teclado).
[RequireComponent(typeof(Selectable))]
public class SelecionarAoPassarRato : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData dados)
    {
        Selectable s = GetComponent<Selectable>();
        if (s != null && s.interactable && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }
}
