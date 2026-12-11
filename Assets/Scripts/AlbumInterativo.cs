using UnityEngine;
using UnityEngine.InputSystem;

public class AlbumInterativo : MonoBehaviour
{
    public GameObject painelAlbum;
    public AnimacaoConquista animacaoConquistaHeroi;

    void Update()
    {
        if (painelAlbum == null || painelAlbum.activeSelf)
            return;

        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
            return;

        Camera camera = Camera.main;
        if (camera == null)
        {
            Debug.LogError("Não foi encontrada uma câmera com a tag MainCamera para abrir o álbum.");
            return;
        }

        Vector2 worldPosition = camera.ScreenToWorldPoint(pointer.position.ReadValue());
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null && collider.OverlapPoint(worldPosition))
            AbrirAlbum();
    }

    public void AbrirAlbum()
    {
        if (painelAlbum != null)
        {
            painelAlbum.SetActive(true);
            VerificarHeroi();
        }
    }

    void VerificarHeroi()
    {
        bool todasConquistadas =
            SistemaFigurinhas.EstaDesbloqueada("DonaBiscoito") &&
            SistemaFigurinhas.EstaDesbloqueada("CapitaoBigode") &&
            SistemaFigurinhas.EstaDesbloqueada("Luna") &&
            SistemaFigurinhas.EstaDesbloqueada("Zeca");

        if (todasConquistadas &&
            !SistemaFigurinhas.EstaDesbloqueada("HeroiVizinhanca"))
        {
            if (animacaoConquistaHeroi != null)
            {
                animacaoConquistaHeroi.MostrarConquista();

                GerenciadorAlbum gerenciador = painelAlbum.GetComponent<GerenciadorAlbum>();
                if (gerenciador != null)
                    gerenciador.AtualizarAlbum();
            }
            else
            {
                Debug.LogError("Animação do Herói não configurada!");
            }
        }
    }

    public void FecharAlbum()
    {
        if (painelAlbum != null)
            painelAlbum.SetActive(false);
    }
}