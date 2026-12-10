// =====================================================================
//  SCRIPT SonsDosCaminhos - Corresponde ao Caminho para o SOM
// =====================================================================

using System.Collections.Generic;   
using UnityEngine;

public class SonsDosCaminhos : ScriptableObject // busca um assets com o nome dado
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