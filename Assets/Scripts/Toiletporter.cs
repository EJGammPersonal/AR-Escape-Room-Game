using UnityEngine;
using UnityEngine.UIElements;

public class Toiletporter : MonoBehaviour
{
    public Transform teleporter;
    public Transform item;
     public void OnCollisionEnter(Collision collision)
        {
            if(collision.gameObject.CompareTag("Toiletporter"))
            {   
                Debug.Log("TeleporterActive");
                item.position = teleporter.position;
            }
        }           
}
