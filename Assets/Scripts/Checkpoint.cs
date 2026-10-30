
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Sprites")]
    public Sprite checkpointIntacto;
    public Sprite checkpointQuebrado;

    private SpriteRenderer spriteRenderer;
    private bool activated = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError("Checkpoint precisa de um Sprite Renderer!");
            return;
        }

        spriteRenderer.sprite = checkpointIntacto;
    }

    // Jogador entra na zona
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();

            if (player != null)
            {
                player.EnterCheckpoint(this);
            }
        }
    }

    // Jogador sai da zona
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();

            if (player != null)
            {
                player.ExitCheckpoint(this);
            }
        }
    }

    // Ativar checkpoint
    public void ActivateCheckpoint()
    {
        if (activated || spriteRenderer == null)
            return;

        activated = true;

        spriteRenderer.sprite = checkpointQuebrado;

        Debug.Log("Checkpoint ativado!");
    }
}
