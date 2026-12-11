
using UnityEngine;
using TMPro;

public class DialogoParqueAntes : MonoBehaviour
{
    [SerializeField] private DublagemDialogo dublagem = new DublagemDialogo();
    [SerializeField] private DublagemPerguntaEmocao vozesEmocao = new DublagemPerguntaEmocao();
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
        "Oi, Luna! O que aconteceu?",
        "Theo! Está tudo tão escuro aqui...\n",
        "Nossa você está tremendo! Posso ajudar?",
        "Eu queria brincar no parque, mas ouvi uns barulhos estranhos e meu coração começou a bater bem rápido..."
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

        if (emocao == "Medo")
        {
            falasFeedback = new string[]
            {
                "Muito bem! Luna parece estar com medo.",

                "Ela está tremendo e seu coração está batendo rápido."
            };
        }
        else
        {
            falasFeedback = new string[]
            {
                "Boa tentativa! Você escolheu " + emocao +
                ", mas Luna parece estar com medo.",

                "Percebeu que ela está tremendo e que seu coração está batendo rápido?"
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

        nomePersonagem.text = "Luna";

        textoDialogo.text =
            "Obrigada Theo! Agora estou me sentindo muito mais segura!\n" +
            "Sim! Posso usar minha lanterna, " +
            "abraçar meu ursinho ou pedir ajuda " +
            "a alguém em quem confio.\n";
    }
}
