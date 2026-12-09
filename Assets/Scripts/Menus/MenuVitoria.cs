using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ecrã de Vitória: aparece quando o jogador atravessa o Portal construído (o Portal chama Mostrar()).
// Botões: Continue (próxima cena), Restart Level e Main Menu.
public class MenuVitoria : MonoBehaviour
{
    public static bool Visivel { get; private set; }

    public GameObject raiz;
    [Tooltip("Cena que o Continue abre. Vazio = próximo nível da lista (Niveis.CENAS) ou, no último, o menu de níveis.")]
    public string proximaCena = "";
    public string cenaMenuPrincipal = "MainMenu";

    [Header("Botões")]
    public Button botaoContinue;
    public Button botaoRestart;
    public Button botaoMainMenu;

    [Header("Estatísticas")]
    public TMP_Text textoBaterias;
    public TMP_Text textoTempo;
    [Tooltip("3 triângulos de classificação (cheios conforme as baterias apanhadas)")]
    public Image[] triangulos;
    public Sprite trianguloCheio;
    public Sprite trianguloVazio;

    [Header("Efeitos")]
    public RectTransform raios;
    [Tooltip("Graus por segundo (0 = parados)")]
    public float velocidadeRaios = 4f;
    public RectTransform zonaParticulas;
    public Sprite[] particulas;
    public int numeroParticulas = 40;

    readonly List<(RectTransform rt, Vector2 vel, float rot)> confettis = new List<(RectTransform, Vector2, float)>();

    void Awake()
    {
        Visivel = false;
        if (botaoContinue != null) botaoContinue.onClick.AddListener(Continuar);
        if (botaoRestart != null) botaoRestart.onClick.AddListener(Repetir);
        if (botaoMainMenu != null) botaoMainMenu.onClick.AddListener(IrParaMenuPrincipal);
    }

    void Start()
    {
        if (raiz != null) raiz.SetActive(false);
    }

    void OnDestroy()
    {
        Visivel = false;
    }

    public void Mostrar()
    {
        if (Visivel) return;
        Visivel = true;
        Sons.Tocar(Sons.VITORIA);
        Time.timeScale = 0f;
        PlayerMovement jogador = FindFirstObjectByType<PlayerMovement>();
        if (jogador != null) jogador.enabled = false;
        if (raiz != null) raiz.SetActive(true);

        int apanhadas = EstatisticasNivel.BateriasApanhadas;
        int total = EstatisticasNivel.TotalBaterias;
        if (textoBaterias != null) textoBaterias.text = apanhadas + "/" + total;
        if (textoTempo != null) textoTempo.text = EstatisticasNivel.TempoFormatado();

        // classificação: 1 triângulo por acabar + até 2 pelas baterias apanhadas
        int estrelas = 1 + (total > 0 ? Mathf.FloorToInt(2f * apanhadas / total) : 2);
        Niveis.RegistarVitoria(SceneManager.GetActiveScene().name, estrelas);   // desbloqueia o seguinte e guarda os triângulos
        if (triangulos != null)
            for (int i = 0; i < triangulos.Length; i++)
                if (triangulos[i] != null) triangulos[i].sprite = i < estrelas ? trianguloCheio : trianguloVazio;

        CriarConfettis();
        if (botaoContinue != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(botaoContinue.gameObject);
    }

    void Update()
    {
        if (!Visivel) return;
        float dt = Time.unscaledDeltaTime;
        if (raios != null && velocidadeRaios != 0f)
            raios.Rotate(0f, 0f, velocidadeRaios * dt);

        if (zonaParticulas != null)
        {
            float alturaZona = zonaParticulas.rect.height;
            for (int i = 0; i < confettis.Count; i++)
            {
                var c = confettis[i];
                c.rt.anchoredPosition += c.vel * dt;
                c.rt.Rotate(0f, 0f, c.rot * dt);
                if (c.rt.anchoredPosition.y < -alturaZona - 20f)   // volta a cair do topo
                    c.rt.anchoredPosition = new Vector2(Random.Range(0f, zonaParticulas.rect.width), 20f);
            }
        }

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null &&
            Controls.ReadVector(Controls.NAVIGATE).y != 0f && botaoContinue != null)
            EventSystem.current.SetSelectedGameObject(botaoContinue.gameObject);
    }

    void CriarConfettis()
    {
        if (zonaParticulas == null || particulas == null || particulas.Length == 0 || confettis.Count > 0) return;
        Rect r = zonaParticulas.rect;
        for (int i = 0; i < numeroParticulas; i++)
        {
            GameObject go = new GameObject("Confetti", typeof(RectTransform));
            go.transform.SetParent(zonaParticulas, false);
            Image im = go.AddComponent<Image>();
            im.sprite = particulas[Random.Range(0, particulas.Length)];
            im.raycastTarget = false;
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            float tam = Random.Range(10f, 18f);
            rt.sizeDelta = new Vector2(tam, tam);
            rt.anchoredPosition = new Vector2(Random.Range(0f, r.width), -Random.Range(0f, r.height));
            confettis.Add((rt, new Vector2(Random.Range(-25f, 25f), -Random.Range(60f, 160f)), Random.Range(-180f, 180f)));
        }
    }

    public void Continuar()
    {
        // Vazio = próximo nível da lista (Niveis.CENAS); depois do último volta ao menu de níveis
        string cena = !string.IsNullOrEmpty(proximaCena) ? proximaCena : Niveis.Seguinte(SceneManager.GetActiveScene().name);
        if (string.IsNullOrEmpty(cena))
        {
            IrParaMenuPrincipal();
            return;
        }
        Sair(cena);
    }

    public void Repetir()
    {
        Sair(SceneManager.GetActiveScene().name);
    }

    public void IrParaMenuPrincipal()
    {
        Niveis.AbrirMenuNiveis = true;   // no Menu Inicial abre logo o menu de níveis
        Sair(cenaMenuPrincipal);
    }

    void Sair(string cena)
    {
        Visivel = false;
        Time.timeScale = 1f;
        Checkpoint.existeCheckpointAtivo = false;
        SceneManager.LoadScene(cena);
    }
}
