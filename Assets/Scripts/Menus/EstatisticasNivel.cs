// =====================================================================
//  SCRIPT EstatisticasNivel
// =====================================================================

using UnityEngine;
using UnityEngine.SceneManagement;

public class EstatisticasNivel : MonoBehaviour
{
    // =========================== Variáveis ===========================

    public static float Tempo { get; private set; }
    public static int TotalBaterias { get; private set; }

    static EstatisticasNivel instancia;

    // =========================== Criação ===========================

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Criar()
    {
        if (instancia != null) return;
        GameObject go = new GameObject("EstatisticasNivel");
        DontDestroyOnLoad(go);
        instancia = go.AddComponent<EstatisticasNivel>();
        instancia.Reiniciar();
        SceneManager.sceneLoaded += (cena, modo) => { if (instancia != null) instancia.Reiniciar(); };
    }

    void Reiniciar() // Define o tempo a zero e conta o numero de baterias no nivel
    {
        Tempo = 0f;
        TotalBaterias = FindObjectsByType<Bateria>(FindObjectsSortMode.None).Length;
    }

    // =========================== Eventos ===========================

    void Update()
    {
        Tempo += Time.deltaTime;
    }

    // =========================== Funções ===========================

    public static int BateriasApanhadas
    {
        get
        {
            int restantes = FindObjectsByType<Bateria>(FindObjectsSortMode.None).Length;
            return Mathf.Max(0, TotalBaterias - restantes);
        }
    }

    public static string TempoFormatado()
    {
        int t = Mathf.FloorToInt(Tempo);
        return (t / 60).ToString("00") + ":" + (t % 60).ToString("00");
    }
}
