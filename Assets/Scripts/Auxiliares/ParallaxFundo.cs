// =====================================================================
//  SCRIPT ParallaxFundo
// =====================================================================

using UnityEngine;

public class ParallaxFundo : MonoBehaviour
{
    public Transform cam;
    [Range(0f, 1f)] public float fatorX = 0.7f;
    [Range(0f, 1f)] public float fatorY = 0.4f;

    // =========================== Variáveis ===========================

    Vector3 inicio;
    Vector3 inicioCam;

    // =========================== Eventos ===========================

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
