// =====================================================================
//  SCRIPT Icon Interativo
// =====================================================================
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class IconeInteracao : MonoBehaviour
{
    [Tooltip("Imagem com teclado ")]
    public Sprite spriteTeclado;
    [Tooltip("Ação do Input System deste aviso: a sprite é a do botão do comando ligado a ela")]
    public string acao = Controls.INTERACT;
    [Tooltip("(Opcional) Só é usada se não houver sprite nos caminhos de TeclasUI para este botão")]
    public Sprite spriteComandoReserva;

    // =========================== Variáveis ===========================

    SpriteRenderer sprite;   

    // =========================== Eventos ===========================

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        if (spriteTeclado == null) spriteTeclado = sprite.sprite;
    }

    void OnEnable() 
    {
        DispositivoAtual.AoMudar += Atualizar;
        TeclasUI.AoMudarSprites += Atualizar;
        Atualizar();
    }

    void OnDisable()
    {
        DispositivoAtual.AoMudar -= Atualizar;
        TeclasUI.AoMudarSprites -= Atualizar;
    }

    // =========================== Funções ===========================

    public void Configurar(Sprite teclado, Sprite comandoReserva, string nomeAcao = null)
    {
        if (teclado != null) spriteTeclado = teclado;
        spriteComandoReserva = comandoReserva;
        if (!string.IsNullOrEmpty(nomeAcao)) acao = nomeAcao;
        Atualizar();
    }

    // Escolhe e mostra a sprite certa para o dispositivo atual
    public void Atualizar()
    {
        // Pode ser chamado (pelo Configurar) antes do Awake ter corrido
        if (sprite == null) sprite = GetComponent<SpriteRenderer>();

        // Por defeito: imagem do teclado
        Sprite s = spriteTeclado;

        if (DispositivoAtual.UsaComando)
        {
            Sprite doComando = TeclasUI.SpriteDaAcao(acao);

            if (doComando == null) doComando = spriteComandoReserva;
            if (doComando != null) s = doComando;
        }
        
        if (s != null) sprite.sprite = s;
    }
}