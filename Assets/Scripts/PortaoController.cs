using UnityEngine;
using System.Collections;

public class PortaoController : MonoBehaviour
{
    [Header("Arraste o Portão aqui")]
    public Transform portao;          // o objeto do portão

    [Header("Posições Y")]
    public float yFechado = 7f;       // Y quando fechado
    public float yAberto  = 19f;      // Y quando aberto
    public float velocidade = 3f;     // quão rápido sobe

    private bool estaAbrindo = false;

    // Chame essa função no clique do botão
    public void AbrirPortao()
    {
        if (!estaAbrindo)
            StartCoroutine(MoverPortao());
    }

    private IEnumerator MoverPortao()
    {
        estaAbrindo = true;

        Vector3 destino = portao.position;
        destino.y = yAberto;

        while (Vector3.Distance(portao.position, destino) > 0.01f)
        {
            portao.position = Vector3.MoveTowards(
                portao.position,
                destino,
                velocidade * Time.deltaTime
            );
            yield return null;
        }

        portao.position = destino;
        estaAbrindo = false;
    }
}