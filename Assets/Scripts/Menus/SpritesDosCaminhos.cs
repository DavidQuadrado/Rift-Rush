using System.Collections.Generic;
using UnityEngine;

// Lista "caminho -> sprite" usada só na build do jogo (fora do editor não se pode ler
// uma sprite pelo caminho). É criada sozinha antes da build e apagada a seguir.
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
