using JetBrains.Annotations;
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
        //Gatilho
        float distancia = Vector3.Distance(transform.position,
            AlvoF.transform.position);

        if(distancia > 2)
        {
            Agente.SetDestination(AlvoF.transform.position);
            Agente.speed = 30;
            minhaAnimacao.SetBool("Grounded", true);
            minhaAnimacao.SetFloat("Speed", 1.0f);
        }
        else
        {
            Agente.speed = 0;
            minhaAnimacao.SetBool("Grounded", true);
            minhaAnimacao.SetFloat("Speed", 0.0f);
            minhaAnimacao.SetTrigger("Ataque");
        }


    }

    public int hp = 2;
    private void OnTriggerEnter(Collider colisor)
    {
        if (colisor.gameObject.tag == "DanoHeroi")
        {
           Destroy(this.gameObject);
        }
    }



}
