using UnityEngine;

public class Vida : MonoBehaviour
{

    public int hp = 10;

    private void OnTriggerEnter(Collider colisor)
    {
        if(colisor.gameObject.tag == "DanoInimigo")
        {
            hp--;
            if(hp == 0)
            {
                Destroy(this.gameObject);
            }
        }
    }


}
