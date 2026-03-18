    using UnityEngine;

public class AgenteV1 : MonoBehaviour
{

    public GameObject Alvo;

    void Start()
    {
        
    }

    void Update()
    {/*
        transform.position = Vector3.MoveTowards(transform.position,
            Alvo.transform.position,
            0.01f);*/
        Vector3 Destino = Vector3.MoveTowards(transform.position,
            Alvo.transform.position,
            0.01f);

        transform.position = new Vector3(Destino.x, 1, Destino.z);
    }
}
