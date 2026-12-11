// =====================================================================
//  SCRIPT SkaterMenu - Animação
// =====================================================================

using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SkaterMenu : MonoBehaviour
{
    [Tooltip("Velocidade em píxeis do Canvas por segundo")]
    public float velocidade = 240f;
    [Tooltip("Pausa (segundos) fora do ecrã antes de voltar a entrar")]
    public float pausaFora = 1.5f;

    // =========================== Variáveis ===========================

    RectTransform rt;
    RectTransform pai;
    float espera;

    // =========================== Eventos ===========================

    void Awake()
    {
        rt = (RectTransform)transform;
        pai = rt.parent as RectTransform;
    }

    void Update()
    {
        if (pai == null) return;
        float largura = pai.rect.width;

        if (espera > 0f)
        {
            espera -= Time.unscaledDeltaTime;
            return;
        }


        Vector2 p = rt.anchoredPosition;
        p.x += velocidade * Time.unscaledDeltaTime;
        if (p.x > largura + 40f)
        {
            p.x = -rt.rect.width - 40f;
            espera = pausaFora;
        }
        rt.anchoredPosition = p;
    }
}
