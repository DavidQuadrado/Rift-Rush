using System.Collections.Generic;
using UnityEngine;

// Lista "caminho -> som" usada só na build do jogo (fora do editor não se pode ler
// um som pelo caminho). É criada sozinha antes da build e apagada a seguir.
public class SonsDosCaminhos : ScriptableObject
{
    public const string NOME = "RiftRush_Sons";

    public List<string> caminhos = new List<string>();
    public List<AudioClip> sons = new List<AudioClip>();

    public AudioClip Procurar(string caminho)
    {
        int i = caminhos.IndexOf(caminho);
        return i >= 0 && i < sons.Count ? sons[i] : null;
    }
}
