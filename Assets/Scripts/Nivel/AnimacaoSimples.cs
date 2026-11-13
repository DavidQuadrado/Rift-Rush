using UnityEngine;

// Anima um SpriteRenderer a trocar de sprite (para decoração: holograma, placas néon...).
[RequireComponent(typeof(SpriteRenderer))]
public class AnimacaoSimples : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 8f;

    SpriteRenderer sr;
    float tempo;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        tempo = Random.value * 10f;   // para os objetos iguais não piscarem todos ao mesmo tempo
    }

    void Update()
    {
        if (frames == null || frames.Length == 0) return;
        tempo += Time.deltaTime;
        sr.sprite = frames[(int)(tempo * fps) % frames.Length];
    }
}
