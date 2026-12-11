
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class JogoMemoriaCorreios : MonoBehaviour
{
    [SerializeField] private DublagemDialogo dublagem = new DublagemDialogo();
    [Header("Cartas")]
    public GameObject prefabCarta;
    public Transform gradeCartas;
    public Sprite[] imagensPares;

    [Header("Interface")]
    public ProgressoEstrelas progressoEstrelas;
    public GameObject painelMensagemPar;
    public TMP_Text textoMensagemPar;

    private CartaMemoria primeiraCarta;
    private CartaMemoria segundaCarta;

    private int paresEncontrados = 0;
    private bool bloqueado = false;

    private string[] mensagens = {
        "Quando faço uma pausa pra tomar meu cházinho eu me sinto mais tranquilo.",

        "Olhar as fotos dos meus gatinhos fofos sempre me faz sorrir.",

        "Respirar devagar me ajuda a relaxar e pensar com mais calma.",

        "Tantas cartas espalhadas! Quando tá tudo bagunçado eu fico frustrado, porque não encontro o que preciso.",

        "Esse barulho alto do alarme me incomoda e me deixa agitado!"
    };

    public void IniciarJogo()
    {
        StopAllCoroutines();

        primeiraCarta = null;
        segundaCarta = null;
        paresEncontrados = 0;
        bloqueado = false;

        painelMensagemPar.SetActive(false);
        AtualizarProgresso();

        foreach (Transform filho in gradeCartas)
        {
            Destroy(filho.gameObject);
        }

        List<int> ids = new List<int>();

        for (int i = 0; i < 5; i++)
        {
            ids.Add(i);
            ids.Add(i);
        }

        for (int i = ids.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            int temp = ids[i];
            ids[i] = ids[j];
            ids[j] = temp;
        }

        foreach (int id in ids)
        {
            GameObject objeto = Instantiate(
                prefabCarta,
                gradeCartas
            );

            CartaMemoria carta =
                objeto.GetComponent<CartaMemoria>();

            carta.Configurar(
                id,
                imagensPares[id],
                this
            );
        }
    }

    public void SelecionarCarta(CartaMemoria carta)
    {
        if (bloqueado) return;
        if (carta == primeiraCarta) return;

        carta.Revelar();

        if (primeiraCarta == null)
        {
            primeiraCarta = carta;
            return;
        }

        segundaCarta = carta;
        bloqueado = true;

        StartCoroutine(VerificarPar());
    }

    IEnumerator VerificarPar()
    {
        yield return new WaitForSeconds(0.8f);

        if (primeiraCarta.ObterId() ==
            segundaCarta.ObterId())
        {
            primeiraCarta.MarcarEncontrada();
            segundaCarta.MarcarEncontrada();

            paresEncontrados++;
            AtualizarProgresso();

            int id = primeiraCarta.ObterId();

            textoMensagemPar.text = mensagens[id];
            painelMensagemPar.SetActive(true);
            dublagem.Tocar(painelMensagemPar, id);
        }
        else
        {
            primeiraCarta.Esconder();
            segundaCarta.Esconder();

            LimparSelecao();
        }
    }

    public void ContinuarDepoisDoPar()
    {
        painelMensagemPar.SetActive(false);

        LimparSelecao();

        if (paresEncontrados == 5)
        {
            FinalizarJogo();
        }
    }

    void LimparSelecao()
    {
        primeiraCarta = null;
        segundaCarta = null;
        bloqueado = false;
    }

    void AtualizarProgresso()
    {
        if (progressoEstrelas != null)
        {
            progressoEstrelas.Atualizar(paresEncontrados);
        }
    }

    void FinalizarJogo()
    {
        SceneManager.LoadScene("CorreiosDepois");
    }
}
