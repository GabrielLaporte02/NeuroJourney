using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogoPlazaAntes : MonoBehaviour
{
    // FASE 2
    private bool dialogoFinalAtivo = false;

    [Header("Fase 2 - Memória")]
    public GameObject painelMemoria;
    public JogoMemoriaPlaza jogoMemoria;

    [Header("Painéis")]
    public GameObject painelDialogo;
    public GameObject painelPergunta;
    public GameObject painelFeedback;

    [Header("Textos do diálogo")]
    public TMP_Text nomePersonagem;
    public TMP_Text textoDialogo;

    [Header("Texto do feedback")]
    public TMP_Text textoFeedback;

    [Header("Visual e Expressões - Zeca")]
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
        "Zeca",
        "Theo",
        "Zeca"
    };

    private string[] falas = {
        "Oi, Zeca! Nossa, quantos jogos! O que está acontecendo aqui?",
        "THEO! OLHA ISSO! Tem jogo de corrida, de pular, de acertar alvos! Quero jogar TODOS! AGORA!",
        "Uau! Você está com um sorrisão no rosto, falando muito rápido e pulando de um lado para o outro!",
        "É QUE TEM TANTA COISA LEGAL! Nem sei por onde começar! Meu corpo parece que não consegue ficar parado!"
    };

    void Start()
    {
        falaAtual = 0;
        perguntaRespondida = false;
        dialogoFinalAtivo = false;

        if (imagemPersonagemPergunta != null)
            escalaOriginalPergunta = imagemPersonagemPergunta.transform.localScale;

        AtualizarExpressao(spriteAlegria);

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

        AtualizarExpressao(spriteAlegria);
        DestacarNPCPergunta(true);
    }

    public void EscolherEmocao(string emocao)
    {
        DestacarNPCPergunta(false);
        painelPergunta.SetActive(false);
        painelFeedback.SetActive(true);

        perguntaRespondida = true;
        feedbackAtual = 0;

        if (emocao == "Alegria")
        {
            AtualizarExpressao(spriteAlegria);
            falasFeedback = new string[]
            {
                "Isso mesmo! O Zeca está sentindo alegria e muita empolgação.",
                "Observe o sorriso aberto, os olhos brilhando e a energia dele: " +
                "quer jogar todos os jogos e ainda não sabe por onde começar."
            };
        }
        else
        {
            AtualizarExpressao(spriteAlegria);
            falasFeedback = new string[]
            {
                "Boa tentativa! Você escolheu " + emocao +
                ", mas o Zeca está sentindo alegria e empolgação.",
                "Repare no sorriso largo, nos olhos brilhando e na energia dele " +
                "falando rápido e querendo brincar em tudo ao mesmo tempo."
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

        AtualizarExpressao(spriteAlegria);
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

        if (painelMemoria == null)
        {
            Debug.LogError("PainelMemoria não configurado no DialogoPlazaAntes!");
            return;
        }

        if (jogoMemoria == null)
        {
            Debug.LogError("JogoMemoriaPlaza não configurado no DialogoPlazaAntes!");
            return;
        }

        painelMemoria.SetActive(true);
        jogoMemoria.IniciarJogo();
    }

    public void IniciarDialogoFinal()
    {
        dialogoFinalAtivo = true;
        AtualizarExpressao(spriteAlegria);

        painelMemoria.SetActive(false);
        painelDialogo.SetActive(true);

        nomePersonagem.text = "Zeca";

        textoDialogo.text =
            "Theo, você me ajudou a descobrir " +
            "que posso me divertir " +
            "sem precisar jogar tudo ao mesmo tempo!\n" +
            "Posso escolher um jogo, fazer pausas " +
            "e respirar devagar quando precisar.\n" +
            "Assim consigo aproveitar melhor!";
    }
}