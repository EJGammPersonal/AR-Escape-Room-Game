using UnityEngine;

public class Destroyer : MonoBehaviour
{
    public GameObject Poster; 
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Poster"))
        {
            Poster.SetActive(false);
        }
        
    }
}
