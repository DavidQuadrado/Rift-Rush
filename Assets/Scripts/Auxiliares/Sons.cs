// =====================================================================
//  SCRIPT Sons
// =====================================================================

using System.Collections.Generic;  
using UnityEngine;

public static class Sons
{
    // =========================== CAMINHOS DOS SONS ===========================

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
    public static string LASER_VOO      = PASTA + "Inimigos/laser_voo_loop.wav";  
    public static string ROBO_MOTOR     = PASTA + "Inimigos/robo_motor_loop.wav";

    // Menus
    public static string MENU_MOVER     = PASTA + "Menus/menu_mover.wav";
    public static string MENU_SELECIONAR = PASTA + "Menus/menu_selecionar.wav";
    public static string MENU_VOLTAR    = PASTA + "Menus/menu_voltar.wav";
    public static string MENU_START     = PASTA + "Menus/menu_start.wav";
    public static string PAUSA_ABRIR    = PASTA + "Menus/pausa_abrir.wav";
    public static string PAUSA_FECHAR   = PASTA + "Menus/pausa_fechar.wav";
    // Música
    public static string VITORIA        = PASTA + "Musica/vitoria.wav";
    public static string MUSICA_MENU    = PASTA + "Musica/musica_menu.ogg";
    public static string MUSICA_NIVEL   = PASTA + "Musica/musica_nivel_acao_rock.ogg"; // musica gameplay
    public static string[] cenasDoMenu = { "MainMenu" };

    // =========================== VOLUMES ===========================

    public static float volumeEfeitos = 0.8f;   // todos os efeitos
    public static float volumeMusica  = 0.45f;  // música de fundo
    public static float volumeSkate   = 0.18f;  // rodas do skate
    public static float musicaNaPausa = 0.4f;   // a música fica a 40% com o jogo em pausa
    public static float volumeLaserVoo = 0.10f; // laser a voar
    public static float volumeRobo    = 0.5f;   // robô a andar
    public static float alcanceSom    = 8f;    // a partir desta distância da câmara deixa de se ouvir

    // =========================== Lista da Build ===========================

    public static string[] Todos()
    {
        return new[] { SALTO, SALTO_DUPLO, DASH, ATERRAR, SKATE_LOOP, DANO, MORTE, BATERIA, GASTAR, SEM_BATERIAS,
                       PORTAO_ABRIR, CHECKPOINT, PORTAL_CONSTRUIR, PORTAL_ENTRAR, HABILIDADE, LASER, LASER_VOO, ROBO_MOTOR,
                       MENU_MOVER, MENU_SELECIONAR, MENU_VOLTAR, MENU_START, PAUSA_ABRIR, PAUSA_FECHAR, VITORIA,
                       MUSICA_MENU, MUSICA_NIVEL };
    }

    // =========================== Variáveis ===========================

    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    // gestor dos sons
    static GestorSons gestor;

    // =========================== Arranque ===========================

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { cache.Clear(); gestor = null; }

    // Música de fundo: 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void IniciarMusica()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AoCarregarCena;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += AoCarregarCena;

        AoCarregarCena(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    static void AoCarregarCena(UnityEngine.SceneManagement.Scene cena, UnityEngine.SceneManagement.LoadSceneMode modo)
    {
        // quando um cena substitui outra
        if (modo != UnityEngine.SceneManagement.LoadSceneMode.Single) return;
        GarantirOuvinte();

        bool menu = System.Array.IndexOf(cenasDoMenu, cena.name) >= 0;
        TocarMusica(menu ? MUSICA_MENU : MUSICA_NIVEL);
    }

    static void GarantirOuvinte()
    {
        if (Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length > 0) return;
        Camera cam = Camera.main != null ? Camera.main : Object.FindFirstObjectByType<Camera>();
        if (cam != null) cam.gameObject.AddComponent<AudioListener>();
        else Gestor.gameObject.AddComponent<AudioListener>();
    }

    public static void TocarMusica(string caminho)
    {
        Gestor.Musica(Clip(caminho));
    }

    static GestorSons Gestor  // criar um objeto que toca as musicas e toca-as
    {
        get
        {
            if (gestor == null)
            {
                GameObject caixamusica = new GameObject("[Sons]");
                Object.DontDestroyOnLoad(caixamusica);
                gestor = caixamusica.AddComponent<GestorSons>();
            }
            return gestor;
        }
    }

    // =========================== Funções Partilhadas ===========================

    public static void Tocar(string caminho, float volume = 1f)
    {
        AudioClip c = Clip(caminho);
        if (c != null) Gestor.Tocar(c, volume * volumeEfeitos);
    }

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

    public static void TocarUI(string caminho, int prioridade = 0)
    {
        AudioClip c = Clip(caminho);
        if (c != null) Gestor.PedirUI(c, prioridade);
    }

    public static void Loop(Object dono, string caminho, bool tocar, float volume = 1f)
    {
        if (gestor == null && !tocar) return;
        AudioClip c = tocar ? Clip(caminho) : null;
        Gestor.Loop(dono, c, tocar, volume * volumeEfeitos);
    }

    // Som do loop diminui consoante a distancia
    public static void LoopEm(Object dono, string caminho, bool tocar, Vector3 posicao, float volume = 1f)
    {
        if (tocar)
        {
            Camera cam = Camera.main;
            if (cam != null)
                volume *= Mathf.Clamp01(1f - Vector2.Distance(cam.transform.position, posicao) / alcanceSom);
            if (volume <= 0.01f) tocar = false;   // longe demais: desliga
        }
        Loop(dono, caminho, tocar, volume);
    }

    // Transforma o caminho no som (AudioClip)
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

// Gestor de Sons 
public class GestorSons : MonoBehaviour
{
    // ===== Variáveis =====

    readonly List<AudioSource> fontes = new List<AudioSource>();
    readonly Dictionary<Object, AudioSource> loops = new Dictionary<Object, AudioSource>(); 
    AudioClip uiPedido; int uiPrioridade = int.MinValue; float uiVolume = 1f;
    AudioSource musica; // música de fundo

    // ===== Funções =====

    // Troca a música de fundo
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
        musica.volume = 0f;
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

    public void Tocar(AudioClip c, float volume)    // Toca uma vez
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

    // =========================== Eventos ===========================

    void LateUpdate()
    {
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
