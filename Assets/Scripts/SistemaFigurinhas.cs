
using UnityEngine;

public static class SistemaFigurinhas
{
    private static readonly string[] personagens = {
        "DonaBiscoito",
        "CapitaoBigode",
        "Luna",
        "Zeca",
        "HeroiVizinhanca"
    };

    public static void Desbloquear(string personagem)
    {
        PlayerPrefs.SetInt("Figurinha_" + personagem, 1);
        PlayerPrefs.Save();
    }

    public static bool EstaDesbloqueada(string personagem)
    {
        return PlayerPrefs.GetInt(
            "Figurinha_" + personagem, 0
        ) == 1;
    }

    public static bool TodasDesbloqueadas()
    {
        foreach (string personagem in personagens)
        {
            if (!EstaDesbloqueada(personagem))
                return false;
        }

        return true;
    }

    public static bool DeveExibirVideoFinal()
    {
        return TodasDesbloqueadas() &&
            PlayerPrefs.GetInt("VideoFinalAssistido", 0) == 0;
    }

    public static void MarcarVideoFinalAssistido()
    {
        PlayerPrefs.SetInt("VideoFinalAssistido", 1);
        PlayerPrefs.Save();
    }

    public static void Resetar()
    {
        foreach (string personagem in personagens)
        {
            PlayerPrefs.DeleteKey("Figurinha_" + personagem);
        }

        PlayerPrefs.DeleteKey("VideoFinalAssistido");
        PlayerPrefs.Save();
    }
}
