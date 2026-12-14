using UnityEngine;

public class CauldronSwap : MonoBehaviour
{
    public GameObject MainObject;
    public GameObject DisabledObject;
    public GameObject ActivatedObject;
    public Deactivatescript deactivatescript;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == MainObject)
        {
            Debug.Log("Cauldrons Swapped");
            Destroy(MainObject);
            DisabledObject.SetActive(false);
            ActivatedObject.SetActive(true);
        }
    }
}