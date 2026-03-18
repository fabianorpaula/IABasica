using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class AgenteV2 : MonoBehaviour
{
    public List<GameObject> Alvos;
    public int indice = 0;
    void Update()
    {
        //distancia para o alvo
        float distancia = Vector3.Distance(transform.position,
            Alvos[indice].transform.position);
        //Condição
        if (distancia < 2)
        {
            indice++;
            if (indice >= Alvos.Count)
            {
                indice = 0;
            }
        }

        //Movimento
        transform.position = Vector3.MoveTowards(transform.position,
            Alvos[indice].transform.position,
            0.1f);
        
    }
}
