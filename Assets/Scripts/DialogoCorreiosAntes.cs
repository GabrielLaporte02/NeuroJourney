using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogoCorreiosAntes : MonoBehaviour
{
    // FASE 2
    private bool dialogoFinalAtivo = false;

    [Header("Fase 2 - Memória")]
    public GameObject painelMemoria;
    public JogoMemoriaCorreios jogoMemoria;

    [Header("Painéis")]
    public GameObject painelDialogo;
    public GameObject painelPergunta;
    public GameObject painelFeedback;

    [Header("Textos do diálogo")]
    public TMP_Text nomePersonagem;
    public TMP_Text textoDialogo;

    [Header("Texto do feedback")]
    public TMP_Text textoFeedback;

    [Header("Visual e Expressões - Capitão Bigode")]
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
        "Capitão Bigode",
        "Theo",
        "Capitão Bigode"
    };

    private string[] falas = {
        "Oi, Capitão Bigode! Nossa, quantas cartas espalhadas!",
        "Argh! Tenho tantas entregas para fazer! Está tudo bagunçado e nada está saindo como planejei!",
        "Você está falando bem alto, com a testa franzida e a mão fechada. Posso ajudar?",
        "Grrr... Eu queria terminar meu trabalho, mas está tudo tão difícil hoje!"
    };

    void Start()
    {
        falaAtual = 0;
        perguntaRespondida = false;

        if (imagemPersonagemPergunta != null)
            escalaOriginalPergunta = imagemPersonagemPergunta.transform.localScale;

        AtualizarExpressao(spriteRaiva);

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

        AtualizarExpressao(spriteRaiva);
        DestacarNPCPergunta(true);
    }

    public void EscolherEmocao(string emocao)
    {
        DestacarNPCPergunta(false);
        painelPergunta.SetActive(false);
        painelFeedback.SetActive(true);

        perguntaRespondida = true;

        if (emocao == "Raiva")
        {
            AtualizarExpressao(spriteAlegria);
            textoFeedback.text =
                "Muito bem! O Capitão Bigode está sentindo raiva. " +
                "Observe as sobrancelhas bem franzidas, o punho fechado e a expressão tensa, " +
                "mostrando que ele ficou irritado com a bagunça das cartas.";
        }
        else
        {
            AtualizarExpressao(spriteRaiva);
            textoFeedback.text =
                "Boa tentativa! Você escolheu " + emocao +
                ". Mas o Capitão Bigode está sentindo raiva. " +
                "Repare nas sobrancelhas franzidas, no punho cerrado e no tom de voz alto " +
                "por causa das entregas atrasadas.";
        }
    }

    public void ContinuarAposFeedback()
    {
        AtualizarExpressao(spriteRaiva);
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

        nomePersonagem.text = "Capitão Bigode";

        textoDialogo.text =
            "Theo, você me ajudou a descobrir " +
            "coisas que podem me acalmar! " +
            "Quando fico irritado, posso respirar devagar, " +
            "tomar meu chá ou olhar fotos dos meus gatinhos. " +
            "Agora consigo pensar com mais tranquilidade!";
    }
}