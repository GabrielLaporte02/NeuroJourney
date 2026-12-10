using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GerenciadorAlbum : MonoBehaviour
{
    [Header("Figurinhas")]
    public GameObject figurinhaDona;
    public GameObject figurinhaCapitao;
    public GameObject figurinhaLuna;
    public GameObject figurinhaZeca;
    public GameObject figurinhaHeroi;

    [Header("Progresso e Encerramento (Issue #20)")]
    public TMP_Text textoContador;
    public TMP_Text textoEncerramento;

    [Header("Detalhes ao Tocar na Figurinha")]
    public GameObject painelDetalheFigurinha;
    public Image imagemDetalheFigurinha;
    public TMP_Text tituloDetalheFigurinha;
    public TMP_Text descricaoDetalheFigurinha;

    void OnEnable()
    {
        if (painelDetalheFigurinha != null)
            painelDetalheFigurinha.SetActive(false);

        AtualizarAlbum();
    }

    public void AtualizarAlbum()
    {
        bool temDona = SistemaFigurinhas.EstaDesbloqueada("DonaBiscoito");
        bool temCapitao = SistemaFigurinhas.EstaDesbloqueada("CapitaoBigode");
        bool temLuna = SistemaFigurinhas.EstaDesbloqueada("Luna");
        bool temZeca = SistemaFigurinhas.EstaDesbloqueada("Zeca");
        bool temHeroi = SistemaFigurinhas.EstaDesbloqueada("HeroiVizinhanca");

        if (figurinhaDona != null) figurinhaDona.SetActive(temDona);
        if (figurinhaCapitao != null) figurinhaCapitao.SetActive(temCapitao);
        if (figurinhaLuna != null) figurinhaLuna.SetActive(temLuna);
        if (figurinhaZeca != null) figurinhaZeca.SetActive(temZeca);
        if (figurinhaHeroi != null) figurinhaHeroi.SetActive(temHeroi);

        int desbloqueadas = SistemaFigurinhas.ContarDesbloqueadas();
        int total = SistemaFigurinhas.TodasFigurinhas.Length;

        if (textoContador != null)
        {
            textoContador.text = $"Figurinhas: {desbloqueadas}/{total}";
        }

        if (textoEncerramento != null)
        {
            if (desbloqueadas == total)
            {
                textoEncerramento.gameObject.SetActive(true);
                textoEncerramento.text =
                    "Parabéns! Você completou todo o álbum da vizinhança e ajudou " +
                    "todos os amigos a reconhecerem e cuidarem das suas emoções!";
            }
            else
            {
                textoEncerramento.gameObject.SetActive(true);
                textoEncerramento.text =
                    "Toque em uma figurinha conquistada para relembrar a história!";
            }
        }
    }

    public void SelecionarFigurinha(string personagem)
    {
        if (painelDetalheFigurinha == null) return;

        bool desbloqueada = SistemaFigurinhas.EstaDesbloqueada(personagem);
        painelDetalheFigurinha.SetActive(true);

        if (!desbloqueada)
        {
            if (imagemDetalheFigurinha != null) imagemDetalheFigurinha.gameObject.SetActive(false);
            if (tituloDetalheFigurinha != null) tituloDetalheFigurinha.text = "Figurinha Bloqueada";
            if (descricaoDetalheFigurinha != null)
                descricaoDetalheFigurinha.text = "Complete a missão correspondente no mapa para desbloquear esta lembrança!";
            return;
        }

        if (imagemDetalheFigurinha != null)
        {
            imagemDetalheFigurinha.gameObject.SetActive(true);
            Sprite spriteOrigem = ObterSpriteFigurinha(personagem);
            if (spriteOrigem != null)
                imagemDetalheFigurinha.sprite = spriteOrigem;
        }

        switch (personagem)
        {
            case "DonaBiscoito":
                if (tituloDetalheFigurinha != null) tituloDetalheFigurinha.text = "Dona Biscoito — Padaria";
                if (descricaoDetalheFigurinha != null)
                    descricaoDetalheFigurinha.text = "Ajudamos a Dona Biscoito a acolher a tristeza e lembrar das coisas boas que aquecem o coração.";
                break;

            case "CapitaoBigode":
                if (tituloDetalheFigurinha != null) tituloDetalheFigurinha.text = "Capitão Bigode — Correios";
                if (descricaoDetalheFigurinha != null)
                    descricaoDetalheFigurinha.text = "Ajudamos o Capitão Bigode a acalmar a raiva respirando devagar e organizando uma tarefa de cada vez.";
                break;

            case "Luna":
                if (tituloDetalheFigurinha != null) tituloDetalheFigurinha.text = "Luna — Parque";
                if (descricaoDetalheFigurinha != null)
                    descricaoDetalheFigurinha.text = "Ajudamos a Luna a enfrentar o medo do escuro buscando segurança e apoio de quem confia.";
                break;

            case "Zeca":
                if (tituloDetalheFigurinha != null) tituloDetalheFigurinha.text = "Zeca — Praça";
                if (descricaoDetalheFigurinha != null)
                    descricaoDetalheFigurinha.text = "Ajudamos o Zeca a equilibrar a alegria e a empolgação fazendo pausas para aproveitar cada brincadeira.";
                break;

            case "HeroiVizinhanca":
                if (tituloDetalheFigurinha != null) tituloDetalheFigurinha.text = "Herói da Vizinhança";
                if (descricaoDetalheFigurinha != null)
                    descricaoDetalheFigurinha.text = "Conquista máxima! Theo ajudou toda a vizinhança a compreender suas emoções com empatia e carinho.";
                break;
        }
    }

    public void FecharDetalheFigurinha()
    {
        if (painelDetalheFigurinha != null)
            painelDetalheFigurinha.SetActive(false);
    }

    private Sprite ObterSpriteFigurinha(string personagem)
    {
        GameObject obj = personagem switch
        {
            "DonaBiscoito" => figurinhaDona,
            "CapitaoBigode" => figurinhaCapitao,
            "Luna" => figurinhaLuna,
            "Zeca" => figurinhaZeca,
            "HeroiVizinhanca" => figurinhaHeroi,
            _ => null
        };

        if (obj == null) return null;

        Image img = obj.GetComponent<Image>();
        if (img != null && img.sprite != null) return img.sprite;

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        return sr != null ? sr.sprite : null;
    }
}