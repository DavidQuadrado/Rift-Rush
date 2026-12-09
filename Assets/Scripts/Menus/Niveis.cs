using UnityEngine;
using UnityEngine.SceneManagement;

// Lista dos níveis do jogo e progresso do jogador (níveis superados e triângulos).
// O progresso só dura enquanto o jogo está aberto: cada vez que se dá Play (ou se abre o jogo)
// começa tudo do zero, só com o 1.º nível desbloqueado.
// Para acrescentar um nível: põe o nome da cena em CENAS (pela ordem em que se jogam).
public static class Niveis
{
    // ===== NÍVEIS (pela ordem) =====
    public static readonly string[] CENAS =
    {
        "Nivel1_dim1",
        "Nivel2_dim1",
        "Nivel3_dim1",
        "Nivel4_dim1",
        "Nivel5_dim1",
    };
    // ===============================

    // Melhor nº de triângulos de cada nível (0 = ainda não superado)
    static int[] triangulos = new int[CENAS.Length];

    // Pedido para o Menu Inicial abrir logo o menu de níveis (ex.: ao sair de um nível)
    public static bool AbrirMenuNiveis;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        AbrirMenuNiveis = false;
        triangulos = new int[CENAS.Length];   // começa tudo do zero
    }

    public static int Total => CENAS.Length;

    // Posição da cena na lista (-1 se não for um dos níveis)
    public static int Indice(string cena)
    {
        return System.Array.IndexOf(CENAS, cena);
    }

    // Melhor nº de triângulos conseguido no nível (0 = ainda não superado)
    public static int Triangulos(int indice)
    {
        if (indice < 0 || indice >= CENAS.Length) return 0;
        return triangulos[indice];
    }

    public static bool Superado(int indice)
    {
        return Triangulos(indice) > 0;
    }

    // O 1.º nível está sempre aberto; os outros só depois de superar o anterior
    public static bool Desbloqueado(int indice)
    {
        return indice <= 0 || Superado(indice - 1);
    }

    // Chamado pelo ecrã de vitória. Guarda só se for melhor do que o que já havia.
    public static void RegistarVitoria(string cena, int triangulos)
    {
        int i = Indice(cena);
        if (i < 0) return;
        triangulos = Mathf.Clamp(triangulos, 1, 3);
        if (triangulos > Niveis.triangulos[i])
            Niveis.triangulos[i] = triangulos;
    }

    // Nome da cena do nível a seguir (null se for o último ou não for um nível)
    public static string Seguinte(string cena)
    {
        int i = Indice(cena);
        return i >= 0 && i + 1 < CENAS.Length ? CENAS[i + 1] : null;
    }

    public static void Abrir(int indice)
    {
        if (indice < 0 || indice >= CENAS.Length) return;
        Checkpoint.existeCheckpointAtivo = false;   // começa do início, não de um checkpoint antigo
        Time.timeScale = 1f;
        SceneManager.LoadScene(CENAS[indice]);
    }
}
