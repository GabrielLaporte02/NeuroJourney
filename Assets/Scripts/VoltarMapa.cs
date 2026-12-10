
using UnityEngine;
using UnityEngine.SceneManagement;

public class VoltarMapa : MonoBehaviour
{
    public void Voltar()
    {
        if (SistemaFigurinhas.DeveExibirVideoFinal())
        {
            NavegacaoJogo.CarregarCena("VideoFinal");
        }
        else
        {
            NavegacaoJogo.CarregarCena("Mapa");
        }
    }
}
