using UnityEngine;

// Fundo em parallax: mexe-se com a câmara, mas mais devagar (fator 0 = parado, 1 = colado à câmara).
public class ParallaxFundo : MonoBehaviour
{
    public Transform cam;
    [Range(0f, 1f)] public float fatorX = 0.7f;
    [Range(0f, 1f)] public float fatorY = 0.4f;

    Vector3 inicio;
    Vector3 inicioCam;

    void Start()
    {
        if (cam == null && Camera.main != null) cam = Camera.main.transform;
        inicio = transform.position;
        if (cam != null) inicioCam = cam.position;
    }

    void LateUpdate()
    {
        if (cam == null) return;
        Vector3 d = cam.position - inicioCam;
        transform.position = inicio + new Vector3(d.x * fatorX, d.y * fatorY, 0f);
    }
}
