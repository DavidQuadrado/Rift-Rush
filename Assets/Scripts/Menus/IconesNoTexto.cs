using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Põe imagens (botões do comando) dentro de um texto TextMeshPro.
// No texto fica um espaço vazio e a imagem é desenhada por cima, nesse sítio.
// Adicionado sozinho por TeclasUI.Escrever; não precisas de o pôr em nada.
[RequireComponent(typeof(TMP_Text))]
public class IconesNoTexto : MonoBehaviour
{
    [Tooltip("Tamanho da imagem em relação ao tamanho da letra")]
    public float tamanho = 1.25f;

    TMP_Text texto;
    readonly List<Image> imagens = new List<Image>();
    readonly List<int> indices = new List<int>();     // posição de cada marca no texto
    readonly List<Sprite> sprites = new List<Sprite>();

    void Awake() { texto = GetComponent<TMP_Text>(); }

    public void Definir(string conteudo)
    {
        if (texto == null) texto = GetComponent<TMP_Text>();
        indices.Clear();
        sprites.Clear();

        StringBuilder sb = new StringBuilder();
        int i = 0;
        while (i < conteudo.Length)
        {
            char c = conteudo[i];
            if (c == TeclasUI.INICIO)
            {
                int fim = conteudo.IndexOf(TeclasUI.FIM, i + 1);
                if (fim < 0) fim = conteudo.Length;
                string controlo = conteudo.Substring(i + 1, fim - i - 1);
                Sprite s = TeclasUI.SpriteDe(controlo);
                if (s != null)
                {
                    // marca invisível + espaço para a imagem
                    sb.Append("<color=#00000000>");
                    indices.Add(sb.Length);
                    sprites.Add(s);
                    sb.Append('.');
                    sb.Append("</color><space=").Append((tamanho * 0.95f).ToString(System.Globalization.CultureInfo.InvariantCulture)).Append("em>");
                }
                i = fim + 1;
                continue;
            }
            sb.Append(c);
            i++;
        }

        texto.richText = true;
        texto.text = sb.ToString();

        // cria / esconde as imagens necessárias
        while (imagens.Count < sprites.Count)
        {
            GameObject go = new GameObject("Icone Botao", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            Image img = go.GetComponent<Image>();
            img.raycastTarget = false;
            img.preserveAspect = true;
            imagens.Add(img);
        }
        for (int k = 0; k < imagens.Count; k++)
        {
            bool usa = k < sprites.Count;
            imagens[k].gameObject.SetActive(usa);
            if (usa) imagens[k].sprite = sprites[k];
        }

        texto.ForceMeshUpdate(true);
        Posicionar();
    }

    void LateUpdate()
    {
        if (sprites.Count > 0) Posicionar();
    }

    // Põe cada imagem em cima do espaço que lhe foi guardado no texto
    void Posicionar()
    {
        TMP_TextInfo info = texto.textInfo;
        if (info == null) return;

        int k = 0;
        for (int c = 0; c < info.characterCount && k < indices.Count; c++)
        {
            TMP_CharacterInfo ci = info.characterInfo[c];
            if (ci.index != indices[k]) continue;

            float em = ci.pointSize;
            float largura = em * tamanho * 0.95f + (ci.xAdvance - ci.origin);
            TMP_LineInfo linha = info.lineInfo[ci.lineNumber];
            float meio = (linha.ascender + linha.descender) * 0.5f;

            RectTransform rt = imagens[k].rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(em * tamanho, em * tamanho);
            rt.localPosition = new Vector3(ci.origin + largura * 0.5f, meio, 0f);
            rt.localScale = Vector3.one;
            k++;
        }
        // marcas que não apareceram (ex.: texto cortado) ficam escondidas
        for (int j = k; j < sprites.Count && j < imagens.Count; j++)
            imagens[j].enabled = false;
        for (int j = 0; j < k; j++)
            imagens[j].enabled = true;
    }
}
