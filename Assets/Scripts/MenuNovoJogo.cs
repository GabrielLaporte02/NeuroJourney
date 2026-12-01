using UnityEngine;
using UnityEngine.EventSystems;

public class MenuNovoJogo : MonoBehaviour
{
    [SerializeField] private GameObject painel;
    [SerializeField] private GameObject jogar;
    [SerializeField] private GameObject novoJogo;
    [SerializeField] private GameObject cancelar;
    [SerializeField] private NavegacaoJogo navegacao;

    public void Abrir()
    {
        painel.SetActive(true);
        jogar.SetActive(false);
        novoJogo.SetActive(false);
        EventSystem.current?.SetSelectedGameObject(cancelar);
    }

    public void Cancelar()
    {
        painel.SetActive(false);
        jogar.SetActive(true);
        novoJogo.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(novoJogo);
    }

    public void Recomecar()
    {
        if (!painel.activeSelf)
            return;

        PlayerPrefs.DeleteKey("PadariaConcluida");
        PlayerPrefs.DeleteKey("CorreiosConcluido");
        PlayerPrefs.DeleteKey("ParqueConcluido");
        PlayerPrefs.DeleteKey("PlazaConcluida");
        SistemaFigurinhas.Resetar();
        Cancelar();
        navegacao.Jogar();
    }
}
