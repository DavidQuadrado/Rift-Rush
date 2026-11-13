using UnityEngine;
using UnityEngine.Tilemaps;

// Câmara que segue o jogador e não sai dos limites do nível.
// Com "Limites Automaticos" ligado, os limites são calculados no início do jogo a partir
// de todos os Tilemaps da cena: se aumentares o mapa, a câmara acompanha sozinha.
public class CameraSeguir : MonoBehaviour
{
    [Tooltip("Quem a câmara segue. Se vazio, procura o objeto com a tag Player.")]
    public Transform alvo;
    [Tooltip("Tempo (segundos) que a câmara demora a apanhar o jogador. 0 = colada.")]
    public float suavidade = 0.15f;
    [Tooltip("Desvio da câmara em relação ao jogador")]
    public Vector2 desvio = new Vector2(0f, 1f);

    [Header("Limites do nível (em unidades do mundo)")]
    public bool limitar = true;
    [Tooltip("Ligado = calcula os limites a partir dos Tilemaps da cena (ignora os valores abaixo)")]
    public bool limitesAutomaticos = true;
    [Tooltip("Espaço extra à volta do mapa quando os limites são automáticos")]
    public float margem = 0f;
    public Vector2 limiteMin;
    public Vector2 limiteMax;

    Camera cam;
    Vector3 velocidade;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (alvo == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) alvo = p.transform;
        }
        if (limitesAutomaticos)
            CalcularLimites();
        if (alvo != null)
            transform.position = Destino();
    }

    // Junta os limites de todos os Tilemaps com tiles
    public void CalcularLimites() { CalcularLimites(true); }

    void CalcularLimites(bool comprimir)
    {
        bool primeiro = true;
        Bounds total = new Bounds();
        foreach (Tilemap tm in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
        {
            if (comprimir) tm.CompressBounds();
            if (tm.cellBounds.size.x <= 0 || tm.cellBounds.size.y <= 0) continue;
            Vector3 a = tm.CellToWorld(tm.cellBounds.min);
            Vector3 b = tm.CellToWorld(tm.cellBounds.max);
            Bounds bt = new Bounds((a + b) * 0.5f, Vector3.zero);
            bt.Encapsulate(a);
            bt.Encapsulate(b);
            if (primeiro) { total = bt; primeiro = false; }
            else total.Encapsulate(bt);
        }
        if (primeiro) return;   // não há Tilemaps: fica com os valores do Inspector
        limiteMin = new Vector2(total.min.x - margem, total.min.y - margem);
        limiteMax = new Vector2(total.max.x + margem, total.max.y + margem);
    }

    void LateUpdate()
    {
        if (alvo == null) return;
        transform.position = suavidade <= 0f
            ? Destino()
            : Vector3.SmoothDamp(transform.position, Destino(), ref velocidade, suavidade);
    }

    Vector3 Destino()
    {
        Vector3 d = new Vector3(alvo.position.x + desvio.x, alvo.position.y + desvio.y, transform.position.z);
        if (limitar && cam != null && cam.orthographic)
        {
            float h = cam.orthographicSize;
            float w = h * cam.aspect;
            d.x = Mathf.Clamp(d.x, limiteMin.x + w, Mathf.Max(limiteMin.x + w, limiteMax.x - w));
            d.y = Mathf.Clamp(d.y, limiteMin.y + h, Mathf.Max(limiteMin.y + h, limiteMax.y - h));
        }
        return d;
    }

    void OnDrawGizmosSelected()
    {
        if (!limitar) return;
        if (limitesAutomaticos && !Application.isPlaying)
            CalcularLimites(false);   // no editor não mexe nos Tilemaps
        Gizmos.color = Color.cyan;
        Vector3 c = (limiteMin + limiteMax) * 0.5f;
        Vector3 s = limiteMax - limiteMin;
        Gizmos.DrawWireCube(c, s);
    }
}
