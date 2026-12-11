// =====================================================================
//  SCRIPT AnimacaoUI
// =====================================================================

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class AnimacaoUI : MonoBehaviour
{

    public Sprite[] frames;
    public float fps = 6f;

    [Header("Truque (opcional)")]
    public Sprite[] framesTruque;
    public float fpsTruque = 12f;
    [Tooltip("Segundos entre cada truque (0 = nunca)")]
    public float intervaloTruque = 5f;

    // =========================== Variáveis ===========================

    Image imagem;
    float tempo;
    float proximoTruque;
    bool aFazerTruque;
    float tempoTruque;

    // =========================== Eventos ===========================

    void Awake()
    {
        imagem = GetComponent<Image>();
        proximoTruque = intervaloTruque;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;

        if (aFazerTruque)
        {
            tempoTruque += dt;
            int i = (int)(tempoTruque * fpsTruque);
            if (i < framesTruque.Length)
            {
                imagem.sprite = framesTruque[i];
                return;
            }
            aFazerTruque = false;
            tempo = 0f;
        }

        if (framesTruque != null && framesTruque.Length > 0 && intervaloTruque > 0f)
        {
            proximoTruque -= dt;
            if (proximoTruque <= 0f)
            {
                aFazerTruque = true;
                tempoTruque = 0f;
                proximoTruque = intervaloTruque;
                imagem.sprite = framesTruque[0];
                return;
            }
        }


        if (frames == null || frames.Length == 0) return;
        tempo += dt;
        imagem.sprite = frames[(int)(tempo * fps) % frames.Length];
    }
}
