using UnityEngine;
using UnityEngine.UI;

public class PainelOficina : MonoBehaviour
{
    [Header("Arraste os objetos aqui no Inspector")]
    public GameObject nomeOficina;   // arraste o NomeOficina
    public GameObject botaoAbrir;    // arraste o BotaoAbrir

    // Chamado quando o usuário ENTRA na zona
    private void OnTriggerEnter(Collider other)
    {
        if (nomeOficina != null) nomeOficina.SetActive(true);
        if (botaoAbrir != null)  botaoAbrir.SetActive(true);
    }

    // Chamado quando o usuário SAI da zona
    private void OnTriggerExit(Collider other)
    {
        if (nomeOficina != null) nomeOficina.SetActive(false);
        if (botaoAbrir != null)  botaoAbrir.SetActive(false);
    }
}