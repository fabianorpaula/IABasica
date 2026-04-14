using UnityEngine;

public class ControlarAtaque : MonoBehaviour
{
    public GameObject MeuAtaque;

    public void ChamarAtaque()
    {
        MeuAtaque.SetActive(true);
    }

    public void DesativarAtaque()
    {
        MeuAtaque.SetActive(false);
    }
}
