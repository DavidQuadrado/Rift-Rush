// =====================================================================
//  SCRIPT Niveis
// =====================================================================

using UnityEngine;
using UnityEngine.SceneManagement;

public static class Niveis
{
    public static readonly string[] CENAS = // ordem dos niveis
    {
        "Nivel1_dim1","Nivel2_dim1","Nivel3_dim1","Nivel4_dim1","Nivel5_dim1",
    };


    static int[] triangulos = new int[CENAS.Length];

    public static bool AbrirMenuNiveis;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() // reset ao level
    {
        AbrirMenuNiveis = false;
        triangulos = new int[CENAS.Length];
    }

    // =========================== Funções ===========================

    public static int Total => CENAS.Length;

    public static int Indice(string cena)
    {
        return System.Array.IndexOf(CENAS, cena);
    }

    public static int Triangulos(int indice)
    {
        if (indice < 0 || indice >= CENAS.Length) return 0;
        return triangulos[indice];
    }

    public static bool Superado(int indice)
    {
        return Triangulos(indice) > 0;
    }

    public static bool Desbloqueado(int indice)
    {
        return indice <= 0 || Superado(indice - 1);
    }

    public static void RegistarVitoria(string cena, int triangulos)
    {
        int i = Indice(cena);
        if (i < 0) return;

        triangulos = Mathf.Clamp(triangulos, 1, 3);
        if (triangulos > Niveis.triangulos[i])
            Niveis.triangulos[i] = triangulos;
    }

    public static string Seguinte(string cena)
    {
        int i = Indice(cena);
        return i >= 0 && i + 1 < CENAS.Length ? CENAS[i + 1] : null;
    }

    public static void Abrir(int indice)
    {
        if (indice < 0 || indice >= CENAS.Length) return;
        Checkpoint.existeCheckpointAtivo = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(CENAS[indice]);
    }
}
