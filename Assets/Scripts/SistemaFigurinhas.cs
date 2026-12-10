using UnityEngine;

public static class SistemaFigurinhas
{
    public static readonly string[] TodasFigurinhas = {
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
        return PlayerPrefs.GetInt("Figurinha_" + personagem, 0) == 1;
    }

    public static int ContarDesbloqueadas()
    {
        int total = 0;
        foreach (string personagem in TodasFigurinhas)
        {
            if (EstaDesbloqueada(personagem))
                total++;
        }
        return total;
    }

    public static void Resetar()
    {
        foreach (string personagem in TodasFigurinhas)
        {
            PlayerPrefs.DeleteKey("Figurinha_" + personagem);
        }

        PlayerPrefs.Save();
    }
}