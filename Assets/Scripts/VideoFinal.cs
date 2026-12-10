
using UnityEngine;
using UnityEngine.Video;

public class VideoFinal : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    private bool finalizado = false;

    void Start()
    {
        videoPlayer.isLooping = false;
        videoPlayer.loopPointReached += FinalizarVideo;
        videoPlayer.Play();
    }

    void FinalizarVideo(VideoPlayer vp)
    {
        if (finalizado)
            return;

        finalizado = true;

        SistemaFigurinhas.MarcarVideoFinalAssistido();

        NavegacaoJogo.CarregarCena("Menu");
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= FinalizarVideo;
    }
}
