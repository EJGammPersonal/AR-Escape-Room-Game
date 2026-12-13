using UnityEngine;

public class ScrollScript : MonoBehaviour
{
    public GameObject Tool;
    public GameObject DisabledObject;
    public GameObject DisabledObject2;
    public GameObject EnabledObject;
    public Transform spawnTransform;
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Tool)
        {
            Debug.Log("Crystal Ball Added");
            DisabledObject.SetActive(false);
            DisabledObject2.SetActive(false);
            EnabledObject.SetActive(true);
            EnabledObject.transform.position = spawnTransform.position;
        }
    }
}

