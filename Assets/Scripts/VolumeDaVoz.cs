using UnityEngine;

public class VolumeDaVoz : MonoBehaviour
{
    private AudioSource fonte;

    public void Configurar(AudioSource voz)
    {
        fonte = voz;
        Atualizar(GerenciadorAudioPersistente.VolumeDialogos);
    }

    private void OnEnable()
    {
        GerenciadorAudioPersistente.VolumeDialogosAlterado += Atualizar;
        Atualizar(GerenciadorAudioPersistente.VolumeDialogos);
    }

    private void OnDisable()
    {
        GerenciadorAudioPersistente.VolumeDialogosAlterado -= Atualizar;
    }

    private void Atualizar(float volume)
    {
        if (fonte != null)
            fonte.volume = volume;
    }
}
