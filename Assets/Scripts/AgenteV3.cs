using UnityEngine;
using UnityEngine.AI;

public class AgenteV3 : MonoBehaviour
{
    public GameObject AlvoF;
    public NavMeshAgent Agente;

    // Update is called once per frame
    void Update()
    {
        //Agente.SetDestination(AlvoF.transform.position);
    }

    public void Destino(Vector3 novoDestino)
    {
        Agente.SetDestination(novoDestino);
    }
}
