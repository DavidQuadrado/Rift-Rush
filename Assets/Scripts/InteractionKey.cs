// =====================================================================
//  SCRIPT InteractionKey
// =====================================================================

using UnityEngine;

public class InteractionKey : MonoBehaviour
{
    // =========================== Variáveis ===========================

    private SpriteRenderer dono;
    private float altura;

    // =========================== Criar ===========================

    public static InteractionKey Criar(SpriteRenderer dono, Sprite tecla, Sprite comando, string acao,
                                       float tamanho, float altura, int ordem)
    {
        if (dono == null || tecla == null) return null;

        GameObject go = new GameObject("AvisoTecla");
        go.transform.SetParent(dono.transform);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = tecla;
        sr.sortingLayerID = dono.sortingLayerID;
        sr.sortingOrder = ordem;

        go.AddComponent<IconeInteracao>().Configurar(tecla, comando, acao);

        float escalaPai = Mathf.Abs(dono.transform.lossyScale.x);
        if (escalaPai > 0f)
            go.transform.localScale = Vector3.one * (tamanho / escalaPai);

        InteractionKey aviso = go.AddComponent<InteractionKey>();
        aviso.dono = dono;
        aviso.altura = altura;
        aviso.Posicionar();

        go.SetActive(false);
        return aviso;
    }

    // =========================== Funções ===========================

    public void Mostrar(bool mostrar)
    {
        gameObject.SetActive(mostrar);
    }
    void Posicionar()
    {
        if (dono == null) return;
        Bounds b = dono.bounds;
        transform.position = new Vector3(b.center.x, b.max.y + altura, dono.transform.position.z);
    }

    // =========================== Eventos ===========================
    void LateUpdate()
    {
        Posicionar();
    }
}
