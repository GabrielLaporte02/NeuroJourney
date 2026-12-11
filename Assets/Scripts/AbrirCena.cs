
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AbrirCena : MonoBehaviour
{
    [SerializeField] private string nomeDaCena;

    private Collider2D _colisor;

    private void Awake()
    {
        _colisor = GetComponent<Collider2D>();
        if (_colisor == null)
        {
            Debug.LogError("AbrirCena precisa de um Collider2D no mesmo objeto.", this);
        }
    }

    private void Update()
    {
        Pointer ponteiro = Pointer.current;
        if (ponteiro == null || !ponteiro.press.wasPressedThisFrame)
            return;

        Vector2 posicaoTela = ponteiro.position.ReadValue();
        if (PonteiroSobreUI(posicaoTela))
            return;

        Camera camera = Camera.main;
        if (camera == null)
        {
            Debug.LogError("AbrirCena não encontrou uma câmera com a tag MainCamera.", this);
            return;
        }

        Ray raio = camera.ScreenPointToRay(posicaoTela);
        RaycastHit2D hit = Physics2D.GetRayIntersection(raio);
        if (hit.collider == _colisor)
            Abrir();
    }

    private static bool PonteiroSobreUI(Vector2 posicaoTela)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
            return false;

        PointerEventData dadosPonteiro = new PointerEventData(eventSystem)
        {
            position = posicaoTela
        };
        List<RaycastResult> resultados = new List<RaycastResult>();
        eventSystem.RaycastAll(dadosPonteiro, resultados);

        foreach (RaycastResult resultado in resultados)
        {
            if (resultado.module is GraphicRaycaster)
                return true;
        }

        return false;
    }

    private void Abrir()
    {
        if (string.IsNullOrWhiteSpace(nomeDaCena))
        {
            Debug.LogError("AbrirCena não tem uma cena configurada.", this);
            return;
        }

        NavegacaoJogo.CarregarCena(nomeDaCena);
    }
}
