using UnityEngine;

[System.Serializable]
public class DublagemPerguntaEmocao
{
    [SerializeField] private DublagemDialogo pergunta = new DublagemDialogo();
    [SerializeField] private DublagemDialogo medo = new DublagemDialogo();
    [SerializeField] private DublagemDialogo raiva = new DublagemDialogo();
    [SerializeField] private DublagemDialogo alegria = new DublagemDialogo();
    [SerializeField] private DublagemDialogo tristeza = new DublagemDialogo();

    private DublagemDialogo resposta;

    public void TocarPergunta(GameObject painel)
    {
        pergunta.Tocar(painel, 0);
    }

    public void SelecionarResposta(string emocao)
    {
        resposta = emocao switch
        {
            "Medo" => medo,
            "Raiva" => raiva,
            "Alegria" => alegria,
            "Tristeza" => tristeza,
            _ => null
        };
    }

    public void TocarPagina(GameObject painel, int pagina)
    {
        resposta?.Tocar(painel, pagina);
    }
}
