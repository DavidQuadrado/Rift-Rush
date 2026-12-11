// =====================================================================
//  SCRIPT SpritesDosCaminhos
// =====================================================================

using System.Collections.Generic;
using UnityEngine;

public class SpritesDosCaminhos : ScriptableObject
{
    public const string NOME = "RiftRush_SpritesBotoes";

    public List<string> caminhos = new List<string>();
    public List<Sprite> sprites = new List<Sprite>();

    public Sprite Procurar(string caminho)
    {
        int i = caminhos.IndexOf(caminho);
        return i >= 0 && i < sprites.Count ? sprites[i] : null;
    }
}
