using UnityEngine;

[System.Serializable]
public class DublagemDialogo
{
    [SerializeField] private AudioClip[] clipes;
    private AudioSource fonte;

    public void Tocar(GameObject painel, int indice)
    {
        if (fonte != null)
            fonte.Stop();

        if (clipes == null || indice < 0 || indice >= clipes.Length || clipes[indice] == null)
            return;

        // Ao fechar o painel, a Unity também interrompe a voz.
        if (fonte == null)
        {
            fonte = painel.AddComponent<AudioSource>();
            fonte.playOnAwake = false;
            fonte.spatialBlend = 0f;
            painel.AddComponent<VolumeDaVoz>().Configurar(fonte);
        }

        fonte.clip = clipes[indice];
        fonte.Play();
    }
}
