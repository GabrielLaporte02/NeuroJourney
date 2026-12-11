
using UnityEngine;
using TMPro;

public class DialogoPadariaDepois : MonoBehaviour
{
    [SerializeField] private DublagemDialogo dublagem = new DublagemDialogo();

    public GameObject painelDialogoFinal;
    public TMP_Text nomePersonagem;
    public TMP_Text textoDialogo;

    [Header("Conquista")]
    public AnimacaoConquista animacaoConquista;

    private int falaAtual = 0;
    private bool dialogoFinalizado = false;

    private string[] nomes = {
        "Dona Biscoito",
        "Theo",
        "Dona Biscoito"
    };

    private string[] falas = {
        "Theo, querido! Muito obrigada pela sua ajuda!\nEu estou mais animada agora!",

        "Que bom, Dona Biscoito!\nDescobrimos tantas coisas que deixam você feliz!",

        "É verdade! Aprendi que, quando fico triste, posso fazer coisas que gosto para me sentir melhor."
    };

    void Start()
    {
        painelDialogoFinal.SetActive(true);
        MostrarFala();
    }

    void MostrarFala()
    {
        nomePersonagem.text = nomes[falaAtual];
        textoDialogo.text = falas[falaAtual];
        dublagem.Tocar(painelDialogoFinal, falaAtual);
    }

    public void ProximaFala()
    {
        if (dialogoFinalizado)
            return;

        falaAtual++;

        if (falaAtual < falas.Length)
        {
            MostrarFala();
        }
        else
        {
            dialogoFinalizado = true;

            // Marca a padaria como restaurada
            PlayerPrefs.SetInt("PadariaConcluida", 1);
            PlayerPrefs.Save();

            // Esconde o diálogo
            painelDialogoFinal.SetActive(false);

            // Mostra a conquista da figurinha
            // if (animacaoConquista != null)
            // {
            //     animacaoConquista.MostrarConquista();
            // }
            // else
            // {
            //     Debug.LogError(
            //         "AnimacaoConquista não configurada!"
            //     );
            // }
            // Mostra a conquista somente na primeira vez
            if (!SistemaFigurinhas.EstaDesbloqueada("DonaBiscoito"))
            {

                if (animacaoConquista != null)
                {
                    animacaoConquista.MostrarConquista();
                }
                else
                {
                    Debug.LogError("AnimacaoConquista não configurada!");
                }
            }
        }
    }
}
