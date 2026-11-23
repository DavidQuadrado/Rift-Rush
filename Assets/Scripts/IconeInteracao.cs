using UnityEngine;

// Põe-se num objeto com SpriteRenderer (ex.: o aviso da tecla E).
// Troca a imagem conforme o jogador esteja a usar o teclado ou o comando,
// e com o comando escolhe a sprite certa para o tipo de comando (Xbox / PlayStation),
// usando os caminhos de TeclasUI.cs (os mesmos dos menus).
// Os scripts Portao, Portal e Checkpoint já o adicionam sozinhos ao aviso da tecla.
[RequireComponent(typeof(SpriteRenderer))]
public class IconeInteracao : MonoBehaviour
{
    [Tooltip("Imagem com teclado (ex.: TeclaE). Se vazio, usa a que já está no SpriteRenderer.")]
    public Sprite spriteTeclado;
    [Tooltip("Ação do Input System deste aviso: a sprite é a do botão do comando ligado a ela")]
    public string acao = Controls.INTERACT;
    [Tooltip("(Opcional) Só é usada se não houver sprite nos caminhos de TeclasUI para este botão")]
    public Sprite spriteComandoReserva;

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (spriteTeclado == null) spriteTeclado = sr.sprite;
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

    // Configura tudo de uma vez (usado pelos scripts que criam o aviso)
    public void Configurar(Sprite teclado, Sprite comandoReserva, string nomeAcao = null)
    {
        if (teclado != null) spriteTeclado = teclado;
        spriteComandoReserva = comandoReserva;
        if (!string.IsNullOrEmpty(nomeAcao)) acao = nomeAcao;
        Atualizar();
    }

    public void Atualizar()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        Sprite s = spriteTeclado;
        if (DispositivoAtual.UsaComando)
        {
            Sprite doComando = TeclasUI.SpriteDaAcao(acao);
            if (doComando == null) doComando = spriteComandoReserva;
            if (doComando != null) s = doComando;
        }
        if (s != null) sr.sprite = s;
    }
}
