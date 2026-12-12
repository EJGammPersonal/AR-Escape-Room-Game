using UnityEngine;
using UnityEngine.UIElements;

public class Toiletporter : MonoBehaviour
{
    public Transform teleporter;
    public Transform item;
     public void OnCollisionEnter(Collision collision)
        {
            if(collision.gameObject.CompareTag("Teleporter"))
            {   
                Debug.Log("TeleporterActive");
                item.position = teleporter.position;
            }
        }           
}
