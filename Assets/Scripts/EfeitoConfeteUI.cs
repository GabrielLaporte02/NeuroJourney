using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EfeitoConfeteUI : MonoBehaviour
{
    private static readonly Color[] Cores =
    {
        new Color(1f, 0.25f, 0.35f),
        new Color(1f, 0.78f, 0.2f),
        new Color(0.25f, 0.8f, 0.55f),
        new Color(0.35f, 0.65f, 1f),
        new Color(0.75f, 0.4f, 1f)
    };

    private readonly Stack<Image> _pool = new Stack<Image>();

    public static void Reproduzir(Canvas canvas)
    {
        if (canvas == null)
        {
            Debug.LogError("Não foi encontrado um Canvas para exibir o confete.");
            return;
        }

        EfeitoConfeteUI efeito = canvas.GetComponent<EfeitoConfeteUI>();
        if (efeito == null)
            efeito = canvas.gameObject.AddComponent<EfeitoConfeteUI>();

        efeito.StartCoroutine(efeito.Animar());
    }

    private IEnumerator Animar()
    {
        RectTransform area = transform as RectTransform;
        if (area == null)
        {
            Debug.LogError("O efeito de confete precisa estar em um Canvas com RectTransform.");
            yield break;
        }

        const int quantidade = 48;
        const float duracao = 2.4f;
        const float gravidade = 260f;
        List<Image> pecas = new List<Image>(quantidade);
        List<Image> imagens = new List<Image>(quantidade);
        List<Vector2> velocidades = new List<Vector2>(quantidade);
        List<float> rotacoes = new List<float>(quantidade);
        Vector2 tamanhoArea = area.rect.size;

        for (int i = 0; i < quantidade; i++)
        {
            Image imagem = ObterPeca();
            RectTransform peca = imagem.rectTransform;
            peca.SetParent(area, false);
            peca.anchorMin = new Vector2(0.5f, 0.5f);
            peca.anchorMax = new Vector2(0.5f, 0.5f);
            peca.pivot = new Vector2(0.5f, 0.5f);
            peca.anchoredPosition = new Vector2(
                Random.Range(-tamanhoArea.x * 0.5f, tamanhoArea.x * 0.5f),
                tamanhoArea.y * 0.5f + Random.Range(0f, 40f));
            peca.sizeDelta = new Vector2(Random.Range(6f, 11f), Random.Range(9f, 16f));
            peca.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            imagem.color = Cores[Random.Range(0, Cores.Length)];
            imagem.raycastTarget = false;
            imagem.gameObject.SetActive(true);
            imagem.transform.SetAsLastSibling();

            pecas.Add(imagem);
            imagens.Add(imagem);
            velocidades.Add(new Vector2(Random.Range(-120f, 120f), Random.Range(-100f, -20f)));
            rotacoes.Add(Random.Range(-300f, 300f));
        }

        float tempo = 0f;
        while (tempo < duracao)
        {
            float deltaTime = Time.deltaTime;
            tempo += deltaTime;
            float alpha = 1f - Mathf.Clamp01((tempo - 1f) / (duracao - 1f));

            for (int i = 0; i < pecas.Count; i++)
            {
                if (pecas[i] == null)
                    continue;

                RectTransform peca = pecas[i].rectTransform;
                peca.anchoredPosition += velocidades[i] * deltaTime;
                velocidades[i] += Vector2.down * (gravidade * deltaTime);
                peca.Rotate(0f, 0f, rotacoes[i] * deltaTime);

                Color cor = imagens[i].color;
                cor.a = alpha;
                imagens[i].color = cor;
            }

            yield return null;
        }

        foreach (Image peca in pecas)
        {
            if (peca != null)
            {
                peca.gameObject.SetActive(false);
                _pool.Push(peca);
            }
        }
    }

    private Image ObterPeca()
    {
        while (_pool.Count > 0)
        {
            Image peca = _pool.Pop();
            if (peca != null)
                return peca;
        }

        GameObject objeto = new GameObject(
            "Confete",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image));
        return objeto.GetComponent<Image>();
    }
}
