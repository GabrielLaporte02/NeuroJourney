
using UnityEngine;
using TMPro;

public class DialogoPlazaAntes : MonoBehaviour
{
    [SerializeField] private DublagemDialogo dublagem = new DublagemDialogo();
    [SerializeField] private DublagemPerguntaEmocao vozesEmocao = new DublagemPerguntaEmocao();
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
        "Oi, Zeca! Nossa, quantos jogos!",

        "OI THEO! OLHA ISSO! Tem jogo de corrida, pular e acertar alvos!",

        "Uau! Você está falando muito rápido e pulando de um lado para o outro!",

        "TEM TANTA COISA LEGAL! Nem sei por onde começar!"
    };

    void Start()
    {
        falaAtual = 0;
        perguntaRespondida = false;
        dialogoFinalAtivo = false;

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

        if (emocao == "Alegria")
        {
            falasFeedback = new string[]
            {
                "Isso mesmo! Zeca parece estar muito alegre e empolgado!",

                "Ele está com tanta energia que quer jogar tudo e não sabe por onde começar!"
            };
            // textoFeedback.text =
            //     "Muito bem! Zeca parece estar muito alegre " +
            //     "e empolgado!\nEle quer brincar em todos os jogos " +
            //     "ao mesmo tempo e está com tanta energia " +
            //     "que não sabe por onde começar!";
        }
        else
        {
            falasFeedback = new string[]
            {
                "Boa tentativa! Você escolheu " + emocao +
                ", mas Zeca parece estar muito alegre e empolgado!",

                "Percebeu como ele fala rápido e quer brincar em tudo ao mesmo tempo?"
            };
            // textoFeedback.text =
            //     "Boa tentativa! Você escolheu " + emocao +
            //     ", mas Zeca parece estar muito alegre " +
            //     "e empolgado!\nPercebeu como ele fala rápido " +
            //     "e quer brincar em tudo ao mesmo tempo?";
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

        if (painelMemoria == null)
        {
            Debug.LogError(
                "PainelMemoria não configurado no DialogoPlazaAntes!"
            );
            return;
        }

        if (jogoMemoria == null)
        {
            Debug.LogError(
                "JogoMemoriaPlaza não configurado no DialogoPlazaAntes!"
            );
            return;
        }

        painelMemoria.SetActive(true);
        jogoMemoria.IniciarJogo();
    }

    public void IniciarDialogoFinal()
    {
        dialogoFinalAtivo = true;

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
