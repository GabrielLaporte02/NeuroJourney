using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogoPadaria : MonoBehaviour
{
    //FASE 2
    private bool dialogoFinalAtivo = false;

    [Header("Fase 2 - Memória")]
    public GameObject painelMemoria;
    public JogoMemoria jogoMemoria;

    [Header("Painéis")]
    public GameObject painelDialogo;
    public GameObject painelPergunta;
    public GameObject painelFeedback;

    [Header("Textos do diálogo")]
    public TMP_Text nomePersonagem;
    public TMP_Text textoDialogo;

    [Header("Texto do feedback")]
    public TMP_Text textoFeedback;

    [Header("Visual e Expressões - Dona Biscoito")]
    public SpriteRenderer spritePersonagemCena;
    public Image imagemPersonagemPergunta;
    public Sprite spriteTristeza;
    public Sprite spriteRaiva;
    public Sprite spriteMedo;
    public Sprite spriteAlegria;

    private Vector3 escalaOriginalPergunta;
    private int falaAtual = 0;
    private bool perguntaRespondida = false;

    private string[] nomes = {
        "Theo",
        "Dona Biscoito",
        "Theo",
        "Dona Biscoito"
    };

    private string[] falas = {
        "Oi, Dona Biscoito! O que aconteceu aqui?",
        "Ah, Theo... Hoje nada está dando certo. Passei a manhã fazendo biscoitos, mas eles perderam todas as cores...",
        "Puxa... Seus olhos estão marejados e seus ombros caídos. Posso ajudar?",
        "Eu adoraria, querido... Mas agora nem tenho vontade de fazer meus biscoitos favoritos..."
    };

    void Start()
    {
        falaAtual = 0;
        perguntaRespondida = false;

        if (imagemPersonagemPergunta != null)
            escalaOriginalPergunta = imagemPersonagemPergunta.transform.localScale;

        AtualizarExpressao(spriteTristeza);

        painelPergunta.SetActive(false);
        painelFeedback.SetActive(false);
        painelDialogo.SetActive(true);

        MostrarFala();
    }

    void AtualizarExpressao(Sprite novaExpressao)
    {
        if (novaExpressao == null) return;

        if (spritePersonagemCena != null)
            spritePersonagemCena.sprite = novaExpressao;

        if (imagemPersonagemPergunta != null)
            imagemPersonagemPergunta.sprite = novaExpressao;
    }

    void DestacarNPCPergunta(bool destacar)
    {
        if (imagemPersonagemPergunta == null) return;

        imagemPersonagemPergunta.transform.localScale = destacar
            ? escalaOriginalPergunta * 1.12f
            : escalaOriginalPergunta;
    }

    void MostrarFala()
    {
        nomePersonagem.text = nomes[falaAtual];
        textoDialogo.text = falas[falaAtual];
    }

    public void ProximaFala()
    {
        if (dialogoFinalAtivo)
        {
            painelDialogo.SetActive(false);
            return;
        }

        if (falaAtual == 2 && !perguntaRespondida)
        {
            MostrarPergunta();
            return;
        }

        falaAtual++;

        if (falaAtual < falas.Length)
        {
            MostrarFala();
        }
        else
        {
            painelDialogo.SetActive(false);
            IniciarFaseMemoria();
        }
    }

    void MostrarPergunta()
    {
        painelDialogo.SetActive(false);
        painelPergunta.SetActive(true);

        AtualizarExpressao(spriteTristeza);
        DestacarNPCPergunta(true);
    }

    public void EscolherEmocao(string emocao)
    {
        DestacarNPCPergunta(false);
        painelPergunta.SetActive(false);
        painelFeedback.SetActive(true);

        perguntaRespondida = true;

        if (emocao == "Tristeza")
        {
            AtualizarExpressao(spriteAlegria);
            textoFeedback.text =
                "Muito bem! A Dona Biscoito está sentindo tristeza. " +
                "Observe as sobrancelhas caídas, as lágrimas nos olhos e a boca curvada para baixo, " +
                "mostrando que ela ficou desanimada porque os biscoitos perderam as cores.";
        }
        else
        {
            AtualizarExpressao(spriteTristeza);
            textoFeedback.text =
                "Boa tentativa! Você escolheu " + emocao +
                ". Mas a Dona Biscoito está sentindo tristeza. " +
                "Repare nas sobrancelhas caídas, nas lágrimas e no jeito desanimado como ela segura o pano " +
                "porque os biscoitos não saíram como esperava.";
        }
    }

    public void ContinuarAposFeedback()
    {
        AtualizarExpressao(spriteTristeza);
        painelFeedback.SetActive(false);
        painelDialogo.SetActive(true);

        falaAtual++;
        MostrarFala();
    }

    public void IniciarFaseMemoria()
    {
        painelDialogo.SetActive(false);
        painelPergunta.SetActive(false);
        painelFeedback.SetActive(false);

        painelMemoria.SetActive(true);
        jogoMemoria.IniciarJogo();
    }

    public void IniciarDialogoFinal()
    {
        dialogoFinalAtivo = true;
        AtualizarExpressao(spriteAlegria);

        painelMemoria.SetActive(false);
        painelDialogo.SetActive(true);

        nomePersonagem.text = "Dona Biscoito";

        textoDialogo.text =
            "Theo, você me ajudou a lembrar " +
            "de tantas coisas importantes! " +
            "Adoro cozinhar, estar com meus netinhos " +
            "e ouvir minhas músicas favoritas. " +
            "Mesmo quando algo dá errado, " +
            "posso encontrar maneiras de me sentir melhor!";
    }
}