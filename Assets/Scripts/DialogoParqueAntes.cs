using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogoParqueAntes : MonoBehaviour
{
    // FASE 2
    private bool dialogoFinalAtivo = false;

    [Header("Fase 2 - Memória")]
    public GameObject painelMemoria;
    public JogoMemoriaParque jogoMemoria;

    [Header("Painéis")]
    public GameObject painelDialogo;
    public GameObject painelPergunta;
    public GameObject painelFeedback;

    [Header("Textos do diálogo")]
    public TMP_Text nomePersonagem;
    public TMP_Text textoDialogo;

    [Header("Texto do feedback")]
    public TMP_Text textoFeedback;

    [Header("Visual e Expressões - Luna")]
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
        "Luna",
        "Theo",
        "Luna"
    };

    private string[] falas = {
        "Oi, Luna! Por que você está aqui tão quietinha?",
        "Theo... Está tudo tão escuro aqui. Ouvi uns barulhos estranhos e meu coração começou a bater bem rápido...",
        "Percebi que você está encolhida e tremendo um pouquinho. Quer me contar o que aconteceu?",
        "Eu queria brincar no parque, mas não consigo chegar perto dos brinquedos..."
    };

    void Start()
    {
        falaAtual = 0;
        perguntaRespondida = false;
        dialogoFinalAtivo = false;

        if (imagemPersonagemPergunta != null)
            escalaOriginalPergunta = imagemPersonagemPergunta.transform.localScale;

        AtualizarExpressao(spriteMedo);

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

        AtualizarExpressao(spriteMedo);
        DestacarNPCPergunta(true);
    }

    public void EscolherEmocao(string emocao)
    {
        DestacarNPCPergunta(false);
        painelPergunta.SetActive(false);
        painelFeedback.SetActive(true);

        perguntaRespondida = true;
        feedbackAtual = 0;

        if (emocao == "Medo")
        {
            AtualizarExpressao(spriteAlegria);
            falasFeedback = new string[]
            {
                "Muito bem! A Luna está sentindo medo.",
                "Observe os olhos arregalados, as mãos perto do peito e a postura encolhida: " +
                "ela se assustou com o escuro e os barulhos."
            };
        }
        else
        {
            AtualizarExpressao(spriteMedo);
            falasFeedback = new string[]
            {
                "Boa tentativa! Você escolheu " + emocao +
                ", mas a Luna está sentindo medo.",
                "Repare nos olhos arregalados, no corpo encolhido e no coração acelerado " +
                "por causa da escuridão e dos barulhos."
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

        AtualizarExpressao(spriteMedo);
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

        nomePersonagem.text = "Luna";

        textoDialogo.text =
            "Obrigada Theo! Agora estou me sentindo muito mais segura!\n" +
            "Sim! Posso usar minha lanterna, " +
            "abraçar meu ursinho ou pedir ajuda " +
            "a alguém em quem confio.\n";
    }
}