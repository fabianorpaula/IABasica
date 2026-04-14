using UnityEngine;
using System.Collections.Generic;
using System.Threading;

public class GerarMontros : MonoBehaviour
{
    public List<GameObject> Monstros;
    public float tempo;
   
    void Update()
    {
        tempo += Time.deltaTime;

        if(tempo > 3)
        {
            int indiceMonstro = Random.Range(0, Monstros.Count);
            Instantiate(Monstros[indiceMonstro],
                transform.position,
                Quaternion.identity);

            tempo = 0;
        }
        
    }
}
