using UnityEngine;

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
        tempo = Random.value * 10f;  
    }

    void Update()
    {
        if (frames == null || frames.Length == 0) return;
        tempo += Time.deltaTime;
        sr.sprite = frames[(int)(tempo * fps) % frames.Length];
    }
}
