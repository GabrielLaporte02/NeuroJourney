
using UnityEngine;
using TMPro;

public class DialogoPadaria : MonoBehaviour
{
    [SerializeField] private DublagemDialogo dublagem = new DublagemDialogo();
    [SerializeField] private DublagemDialogo vozPergunta = new DublagemDialogo();
    [SerializeField] private DublagemDialogo vozResposta = new DublagemDialogo();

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

    private int falaAtual = 0;
    private bool perguntaRespondida = false;

    private string[] falasFeedback;
    private int primeiroClipeResposta;
    private int feedbackAtual = 0;

    private string[] nomes = {
        "Theo",
        "Dona Biscoito",
        "Theo",
        "Dona Biscoito"
    };

    private string[] falas = {
        "Oi, Dona Biscoito! O que aconteceu aqui?",
        "Ah, Theo... Hoje nada está dando certo...",
        "Puxa... Você parece diferente hoje. Posso ajudar?",
        "Eu adoraria, querido... Estou sem vontade de fazer meus biscoitos favoritos..."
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
        vozPergunta.Tocar(painelPergunta, 0);
    }

    public void EscolherEmocao(string emocao)
    {
        painelPergunta.SetActive(false);
        painelFeedback.SetActive(true);
        primeiroClipeResposta = emocao switch
        {
            "Medo" => 0,
            "Raiva" => 2,
            "Alegria" => 4,
            "Tristeza" => 6,
            _ => -2
        };

        perguntaRespondida = true;
        feedbackAtual = 0;

        if (emocao == "Tristeza")
        {
            falasFeedback = new string[]
            {
                "Isso mesmo! Dona Biscoito parece estar triste.",

                "Ela está desanimada porque as coisas não saíram como esperava."
            };
        }
        else
        {
            falasFeedback = new string[]
            {
                "Boa tentativa! Você escolheu " + emocao +
                ", mas Dona Biscoito parece estar triste.",

                "Percebeu como ela está desanimada e sem vontade de fazer biscoitos?"
            };
        }

        MostrarPaginaFeedback();
    }

    private void MostrarPaginaFeedback()
    {
        textoFeedback.text = falasFeedback[feedbackAtual];
        vozResposta.Tocar(painelFeedback, primeiroClipeResposta + feedbackAtual);
    }

    public void ContinuarAposFeedback()
    {
        feedbackAtual++;

        if (feedbackAtual < falasFeedback.Length)
        {
            MostrarPaginaFeedback();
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
