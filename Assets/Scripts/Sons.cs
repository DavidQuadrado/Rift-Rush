using System.Collections.Generic;
using UnityEngine;


public static class Sons
{
    // ===== CAMINHOS DOS SONS =====
    const string PASTA = "Assets/Audio/Sons/";

    // Jogador
    public static string SALTO          = PASTA + "Jogador/jogador_salto.wav";
    public static string SALTO_DUPLO    = PASTA + "Jogador/jogador_salto_duplo.wav";
    public static string DASH           = PASTA + "Jogador/jogador_dash.wav";
    public static string ATERRAR        = PASTA + "Jogador/jogador_aterrar.wav";
    public static string SKATE_LOOP     = PASTA + "Jogador/jogador_skate_loop.wav";
    public static string DANO           = PASTA + "Jogador/jogador_dano.wav";
    public static string MORTE          = PASTA + "Jogador/jogador_morte.wav";
    // Objetos
    public static string BATERIA        = PASTA + "Objetos/bateria_apanhar.wav";
    public static string GASTAR         = PASTA + "Objetos/baterias_gastar.wav";
    public static string SEM_BATERIAS   = PASTA + "Objetos/sem_baterias.wav";
    public static string PORTAO_ABRIR   = PASTA + "Objetos/portao_abrir.wav";
    public static string CHECKPOINT     = PASTA + "Objetos/checkpoint_ativar.wav";
    public static string PORTAL_CONSTRUIR = PASTA + "Objetos/portal_construir.wav";
    public static string PORTAL_ENTRAR  = PASTA + "Objetos/portal_entrar.wav";
    public static string HABILIDADE     = PASTA + "Objetos/habilidade_desbloquear.wav";
    // Inimigos
    public static string LASER          = PASTA + "Inimigos/laser_disparo.wav";
    public static string LASER_VOO      = PASTA + "Inimigos/laser_voo_loop.wav";    // laser a voar (repete)
    public static string ROBO_MOTOR     = PASTA + "Inimigos/robo_motor_loop.wav";   // robô a andar (repete)
    // Menus
    public static string MENU_MOVER     = PASTA + "Menus/menu_mover.wav";
    public static string MENU_SELECIONAR = PASTA + "Menus/menu_selecionar.wav";
    public static string MENU_VOLTAR    = PASTA + "Menus/menu_voltar.wav";
    public static string MENU_START     = PASTA + "Menus/menu_start.wav";
    public static string PAUSA_ABRIR    = PASTA + "Menus/pausa_abrir.wav";
    public static string PAUSA_FECHAR   = PASTA + "Menus/pausa_fechar.wav";
    // Música
    public static string VITORIA        = PASTA + "Musica/vitoria.wav";
    public static string MUSICA_MENU    = PASTA + "Musica/musica_menu.ogg";    // música de fundo do menu inicial
    public static string MUSICA_NIVEL   = PASTA + "Musica/musica_nivel.ogg";   // música de fundo dos níveis
    // Cenas que usam a música do menu (as outras usam a do nível)
    public static string[] cenasDoMenu = { "MainMenu" };
    // =============================

    // ===== VOLUMES (0 a 1) =====
    public static float volumeEfeitos = 0.8f;   // todos os efeitos
    public static float volumeMusica  = 0.45f;  // música de fundo
    public static float volumeSkate   = 0.18f;  // rodas do skate
    public static float musicaNaPausa = 0.4f;   // a música fica a 40% com o jogo em pausa
    public static float volumeLaserVoo = 0.10f; // laser a voar
    public static float volumeRobo    = 0.5f;   // robô a andar
    public static float alcanceSom    = 8f;    // a partir desta distância da câmara deixa de se ouvir
    // ===========================

    public static string[] Todos()
    {
        return new[] { SALTO, SALTO_DUPLO, DASH, ATERRAR, SKATE_LOOP, DANO, MORTE, BATERIA, GASTAR, SEM_BATERIAS,
                       PORTAO_ABRIR, CHECKPOINT, PORTAL_CONSTRUIR, PORTAL_ENTRAR, HABILIDADE, LASER, LASER_VOO, ROBO_MOTOR,
                       MENU_MOVER, MENU_SELECIONAR, MENU_VOLTAR, MENU_START, PAUSA_ABRIR, PAUSA_FECHAR, VITORIA,
                       MUSICA_MENU, MUSICA_NIVEL };
    }

    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    static GestorSons gestor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { cache.Clear(); gestor = null; }

    // Música de fundo: escolhe sozinha a do menu ou a do nível sempre que uma cena abre
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void IniciarMusica()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AoCarregarCena;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += AoCarregarCena;
        AoCarregarCena(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    static void AoCarregarCena(UnityEngine.SceneManagement.Scene cena, UnityEngine.SceneManagement.LoadSceneMode modo)
    {
        if (modo != UnityEngine.SceneManagement.LoadSceneMode.Single) return;
        GarantirOuvinte();
        bool menu = System.Array.IndexOf(cenasDoMenu, cena.name) >= 0;
        TocarMusica(menu ? MUSICA_MENU : MUSICA_NIVEL);
    }

    // Sem um Audio Listener na cena não se ouve nada (era o caso do MainMenu):
    // se faltar, põe um na câmara.
    static void GarantirOuvinte()
    {
        if (Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length > 0) return;
        Camera cam = Camera.main != null ? Camera.main : Object.FindFirstObjectByType<Camera>();
        if (cam != null) cam.gameObject.AddComponent<AudioListener>();
        else Gestor.gameObject.AddComponent<AudioListener>();
    }

    // Muda a música de fundo (se já estiver a tocar a mesma, continua sem recomeçar)
    public static void TocarMusica(string caminho)
    {
        Gestor.Musica(Clip(caminho));
    }

    static GestorSons Gestor
    {
        get
        {
            if (gestor == null)
            {
                GameObject go = new GameObject("[Sons]");
                Object.DontDestroyOnLoad(go);
                gestor = go.AddComponent<GestorSons>();
            }
            return gestor;
        }
    }

    // Toca um som (2D, volume normal)
    public static void Tocar(string caminho, float volume = 1f)
    {
        AudioClip c = Clip(caminho);
        if (c != null) Gestor.Tocar(c, volume * volumeEfeitos);
    }

    // Toca um som que vem de um sítio do mapa: mais baixo quanto mais longe da câmara
    public static void TocarEm(string caminho, Vector3 posicao, float volume = 1f, float alcance = -1f)
    {
        if (alcance <= 0f) alcance = alcanceSom;
        Camera cam = Camera.main;
        if (cam != null)
        {
            float d = Vector2.Distance(cam.transform.position, posicao);
            volume *= Mathf.Clamp01(1f - d / alcance);
        }
        if (volume > 0.01f) Tocar(caminho, volume);
    }

    // Som de menu: se vários pedirem no mesmo frame, toca só o mais importante
    public static void TocarUI(string caminho, int prioridade = 0)
    {
        AudioClip c = Clip(caminho);
        if (c != null) Gestor.PedirUI(c, prioridade);
    }

    // Liga/desliga um som em repetição (ex.: rodas do skate) ligado a um objeto
    public static void Loop(Object dono, string caminho, bool tocar, float volume = 1f)
    {
        if (gestor == null && !tocar) return;
        AudioClip c = tocar ? Clip(caminho) : null;
        Gestor.Loop(dono, c, tocar, volume * volumeEfeitos);
    }

    // Como Loop, mas mais baixo quanto mais longe da câmara (ex.: laser a voar, robô a andar)
    public static void LoopEm(Object dono, string caminho, bool tocar, Vector3 posicao, float volume = 1f)
    {
        if (tocar)
        {
            Camera cam = Camera.main;
            if (cam != null)
                volume *= Mathf.Clamp01(1f - Vector2.Distance(cam.transform.position, posicao) / alcanceSom);
            if (volume <= 0.01f) tocar = false;
        }
        Loop(dono, caminho, tocar, volume);
    }

    public static AudioClip Clip(string caminho)
    {
        if (string.IsNullOrEmpty(caminho)) return null;
        AudioClip c;
        if (cache.TryGetValue(caminho, out c)) return c;
#if UNITY_EDITOR
        c = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(caminho);
        if (c == null) Debug.LogWarning("[Sons] Não encontrei o som '" + caminho + "'.");
#else
        SonsDosCaminhos lista = Resources.Load<SonsDosCaminhos>(SonsDosCaminhos.NOME);
        c = lista != null ? lista.Procurar(caminho) : null;
#endif
        cache[caminho] = c;
        return c;
    }
}

// Objeto escondido que toca os sons (criado sozinho, passa de cena para cena)
public class GestorSons : MonoBehaviour
{
    readonly List<AudioSource> fontes = new List<AudioSource>();
    readonly Dictionary<Object, AudioSource> loops = new Dictionary<Object, AudioSource>();
    AudioClip uiPedido; int uiPrioridade = int.MinValue; float uiVolume = 1f;
    AudioSource musica;

    public void Musica(AudioClip c)
    {
        if (musica == null)
        {
            musica = gameObject.AddComponent<AudioSource>();
            musica.loop = true;
            musica.playOnAwake = false;
            musica.volume = 0f;
        }
        if (c == null) { musica.Stop(); musica.clip = null; return; }
        if (musica.clip == c && musica.isPlaying) return;
        musica.clip = c;
        musica.volume = 0f;   // entra devagar
        musica.Play();
    }

    AudioSource Livre()
    {
        foreach (AudioSource f in fontes)
            if (!f.isPlaying) return f;
        if (fontes.Count < 16)
        {
            AudioSource n = gameObject.AddComponent<AudioSource>();
            n.playOnAwake = false;
            n.ignoreListenerPause = true;
            fontes.Add(n);
            return n;
        }
        return fontes[0];
    }

    public void Tocar(AudioClip c, float volume)
    {
        AudioSource f = Livre();
        f.pitch = 1f;
        f.PlayOneShot(c, volume);
    }

    public void PedirUI(AudioClip c, int prioridade)
    {
        if (prioridade >= uiPrioridade)
        {
            uiPedido = c; uiPrioridade = prioridade; uiVolume = Sons.volumeEfeitos;
        }
    }

    public void Loop(Object dono, AudioClip c, bool tocar, float volume)
    {
        AudioSource f;
        loops.TryGetValue(dono, out f);
        if (!tocar)
        {
            if (f != null && f.isPlaying) f.Stop();
            return;
        }
        if (f == null)
        {
            f = gameObject.AddComponent<AudioSource>();
            f.loop = true;
            f.playOnAwake = false;
            loops[dono] = f;
        }
        f.volume = volume;
        if (f.clip != c) { f.clip = c; f.Stop(); }
        if (!f.isPlaying && c != null) f.Play();
    }

    void LateUpdate()
    {
        // volume da música: mais baixo na pausa, desliga no ecrã de vitória (toca o jingle)
        if (musica != null && musica.clip != null)
        {
            float alvo = Sons.volumeMusica;
            if (MenuVitoria.Visivel) alvo = 0f;
            else if (MenuPausa.Pausado) alvo *= Sons.musicaNaPausa;
            musica.volume = Mathf.MoveTowards(musica.volume, alvo, Time.unscaledDeltaTime * 0.8f);
        }

        if (uiPedido != null)
        {
            Livre().PlayOneShot(uiPedido, uiVolume);
            uiPedido = null;
            uiPrioridade = int.MinValue;
        }

        // loops: param quando o jogo está em pausa e apagam-se quando o dono desaparece
        List<Object> remover = null;
        foreach (var par in loops)
        {
            if (par.Key == null)
            {
                Destroy(par.Value);
                (remover ??= new List<Object>()).Add(par.Key);
                continue;
            }
            if (Time.timeScale == 0f && par.Value.isPlaying) par.Value.Pause();
            else if (Time.timeScale > 0f && par.Value.clip != null && !par.Value.isPlaying && par.Value.time > 0f) par.Value.UnPause();
        }
        if (remover != null) foreach (Object o in remover) loops.Remove(o);
    }
}
