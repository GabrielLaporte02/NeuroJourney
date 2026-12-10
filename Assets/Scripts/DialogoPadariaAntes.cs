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

    private string[] falasFeedback;
    private int feedbackAtual = 0;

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
        feedbackAtual = 0;

        if (emocao == "Tristeza")
        {
            AtualizarExpressao(spriteAlegria);
            falasFeedback = new string[]
            {
                "Isso mesmo! A Dona Biscoito está sentindo tristeza.",
                "Observe as sobrancelhas caídas, as lágrimas e a boca curvada: " +
                "ela ficou desanimada porque os biscoitos perderam as cores."
            };
        }
        else
        {
            AtualizarExpressao(spriteTristeza);
            falasFeedback = new string[]
            {
                "Boa tentativa! Você escolheu " + emocao +
                ", mas a Dona Biscoito está sentindo tristeza.",
                "Repare nas sobrancelhas caídas, nas lágrimas e no jeito desanimado: " +
                "ela está sem vontade de fazer biscoitos porque eles perderam as cores."
            };
        }

        textoFeedback.text = falasFeedback[feedbackAtual];
    }

    public void ContinuarAposFeedback()
    {
        feedbackAtual++;

        if (feedbackAtual < falasFeedback.Length)
        {
            textoFeedback.text = falasFeedback[feedbackAtual];
            return;
        }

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
            "de tantas coisas importantes!\n" +
            "Adoro cozinhar, estar com meus netinhos " +
            "e ouvir minhas músicas favoritas.\n" +
            "Mesmo quando algo dá errado, " +
            "posso encontrar maneiras de me sentir melhor!";
    }
}