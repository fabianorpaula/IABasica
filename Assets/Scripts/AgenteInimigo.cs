using UnityEngine;
using UnityEngine.AI;

public class AgenteInimigo : MonoBehaviour
{
    //Para Onde ele Tem que Ir
    public GameObject AlvoF;
    public NavMeshAgent Agente;
    public Animator minhaAnimacao;
    public bool perseguirHeroi = false;

    public void Start()
    {
        Agente = GetComponent<NavMeshAgent>();
        //Perseguir Objetivo
        if(perseguirHeroi == true)
        {
            AlvoF = GameObject.FindGameObjectWithTag("Player");
        }
        else
        {
            AlvoF = GameObject.FindGameObjectWithTag("Torre");
        }


            


    }

    // Update is called once per frame
    void Update()
    {
        Agente.SetDestination(AlvoF.transform.position);

        minhaAnimacao.SetBool("Grounded", true);
        minhaAnimacao.SetFloat("Speed", 1.0f);
    }

}
