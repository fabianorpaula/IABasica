using UnityEngine;

public class Movimento : MonoBehaviour
{

    public Camera MinhaCamera;
    public float distancia = 100f;
    public AgenteV3 meuAgente;
   
    
    void Update()
    {
        //Verificação
        Ray raio = MinhaCamera.ScreenPointToRay(Input.mousePosition);
        Debug.DrawLine(raio.origin, 
            raio.direction*distancia,
            Color.magenta);

        RaycastHit saida;
        if (Input.GetMouseButton(0))
        {
            if (Physics.Raycast(raio, out saida, distancia))
            {
                Vector3 pontoContato = saida.point;
                Debug.Log("PONTO:" + pontoContato);
                Debug.Log("OBJETO:" + saida.collider.gameObject.name);

                meuAgente.Destino(pontoContato);

            }
        }
        
        
    }
}
