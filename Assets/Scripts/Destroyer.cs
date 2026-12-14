using UnityEngine;

public class Destroyer : MonoBehaviour
{
    public GameObject Poster; 
    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Poster"))
        {
            Poster.SetActive(false);
        }
        
    }
}
