using UnityEngine;

public class DirtScript : MonoBehaviour
{
    public GameObject Tool;
    public GameObject DisabledObject;
    public GameObject EnabledObject;
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Tool)
        {
            Debug.Log("Crystal Ball Added");
            DisabledObject.SetActive(false);
            EnabledObject.SetActive(true);
        }
    }
}