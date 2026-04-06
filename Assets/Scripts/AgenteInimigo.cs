using UnityEngine;
using UnityEngine.AI;

public class AgenteInimigo : MonoBehaviour
{
    //Para Onde ele Tem que Ir
    public GameObject AlvoF;
    //Componente NavMsh
    public NavMeshAgent Agente;

    public void Start()
    {
        Agente = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        Agente.SetDestination(AlvoF.transform.position);
    }

}
