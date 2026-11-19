using UnityEngine;
using UnityEngine.SceneManagement;

// Conta o tempo do nível e as baterias apanhadas (usado nos menus de Pausa e de Vitória).
// Cria-se sozinho quando o jogo arranca: não é preciso pô-lo em nenhum objeto.
public class EstatisticasNivel : MonoBehaviour
{
    public static float Tempo { get; private set; }
    public static int TotalBaterias { get; private set; }

    static EstatisticasNivel instancia;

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

    void Reiniciar()
    {
        Tempo = 0f;
        TotalBaterias = FindObjectsByType<Bateria>(FindObjectsSortMode.None).Length;
    }

    void Update()
    {
        // Time.deltaTime pára quando o jogo está em pausa (timeScale = 0)
        Tempo += Time.deltaTime;
    }

    // Baterias apanhadas = as que existiam no início menos as que ainda estão no nível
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
