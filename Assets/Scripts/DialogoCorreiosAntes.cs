
using UnityEngine;
using TMPro;

public class DialogoCorreiosAntes : MonoBehaviour
{
    [SerializeField] private DublagemDialogo dublagem = new DublagemDialogo();
    [SerializeField] private DublagemPerguntaEmocao vozesEmocao = new DublagemPerguntaEmocao();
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

    private int falaAtual = 0;
    private bool perguntaRespondida = false;

    private string[] falasFeedback;
    private int feedbackAtual = 0;

    private string[] nomes = {
        "Theo",
        "Capitão Bigode",
        "Theo",
        "Capitão Bigode"
    };

    private string[] falas = {
        "Oi Capitão Bigode! Quantas cartas espalhadas!",
        "Tenho tantas entregas para fazer e tá tudo bagunçado!",
        "Você está falando bem alto e parece estar incomodado.\nPosso ajudar?",
        "Eu queria terminar meu trabalho, mas está tudo tão difícil hoje!"
    };

    void Start()
    {
        falaAtual = 0;
        perguntaRespondida = false;

        painelPergunta.SetActive(false);
        painelFeedback.SetActive(false);
        painelDialogo.SetActive(true);

        MostrarFala();
    }

    void MostrarFala()
    {
        nomePersonagem.text = nomes[falaAtual];
        textoDialogo.text = falas[falaAtual];
        dublagem.Tocar(painelDialogo, falaAtual);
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
        vozesEmocao.TocarPergunta(painelPergunta);
    }

    public void EscolherEmocao(string emocao)
    {
        painelPergunta.SetActive(false);
        painelFeedback.SetActive(true);
        vozesEmocao.SelecionarResposta(emocao);

        perguntaRespondida = true;
        feedbackAtual = 0;



        if (emocao == "Raiva")
        {
            falasFeedback = new string[]
            {
                "Isso mesmo!\nO Capitão Bigode parece estar com raiva.",

                "Ele está falando alto e demonstrando irritação porque as coisas estão bagunçadas. "
            };
            // textoFeedback.text =
            //     "Muito bem! O Capitão Bigode parece estar com raiva.\n" +
            //     "Ele está falando alto e demonstrando irritação " +
            //     "porque as coisas não saíram como esperava.";
        }
        else
        {
            falasFeedback = new string[]
            {
                "Boa tentativa! Você escolheu " + emocao +
                ", mas o Capitão Bigode parece estar com raiva.",

                "Percebeu que ele está falando alto e demonstrando irritação com a bagunça?"
            };
        }

        textoFeedback.text = falasFeedback[feedbackAtual];
        vozesEmocao.TocarPagina(painelFeedback, feedbackAtual);
    }

    public void ContinuarAposFeedback()
    {
        feedbackAtual++;

        if (feedbackAtual < falasFeedback.Length)
        {
            textoFeedback.text = falasFeedback[feedbackAtual];
            vozesEmocao.TocarPagina(painelFeedback, feedbackAtual);
            return;
        }

        painelFeedback.SetActive(false);
        painelDialogo.SetActive(true);

        // Avança para a fala seguinte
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
        painelMemoria.SetActive(false);
        painelDialogo.SetActive(true);

        nomePersonagem.text = "Capitão Bigode";

        textoDialogo.text =
            "Theo, você me ajudou a descobrir " +
            "coisas que podem me acalmar!\n" +
            "Quando fico irritado, posso respirar devagar, " +
            "tomar meu chá ou olhar fotos dos meus gatinhos.\n" +
            "Agora consigo pensar com mais tranquilidade!";
    }
}
