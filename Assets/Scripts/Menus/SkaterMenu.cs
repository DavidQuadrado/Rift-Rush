using UnityEngine;

// Faz um elemento da UI atravessar o ecrã da esquerda para a direita e voltar a entrar pela esquerda
// (o personagem a andar de skate no Menu Inicial). Usa o tempo real.
[RequireComponent(typeof(RectTransform))]
public class SkaterMenu : MonoBehaviour
{
    [Tooltip("Velocidade em píxeis do Canvas por segundo")]
    public float velocidade = 240f;
    [Tooltip("Pausa (segundos) fora do ecrã antes de voltar a entrar")]
    public float pausaFora = 1.5f;

    RectTransform rt;
    RectTransform pai;
    float espera;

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
            p.x = -rt.rect.width - 40f;   // volta a entrar pela esquerda
            espera = pausaFora;
        }
        rt.anchoredPosition = p;
    }
}
