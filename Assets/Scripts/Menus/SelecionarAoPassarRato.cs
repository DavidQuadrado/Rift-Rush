// =====================================================================
//  SCRIPT SelecionarAoPassarRato
// =====================================================================

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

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
