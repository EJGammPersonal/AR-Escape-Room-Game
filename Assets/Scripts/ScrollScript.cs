using UnityEngine;

public class ScrollScript : MonoBehaviour
{
    public GameObject MainObject;
    public GameObject DisabledObject;
    public GameObject DisabledObject2;
    public GameObject EnabledObject;
    public Transform spawnTransform;
    public ProgressCheck progressCheck;
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == MainObject)
        {
            EnabledObject.SetActive(true);
            EnabledObject.transform.position = DisabledObject.transform.position;
            Debug.Log("Tome Added");
            DisabledObject.SetActive(false);
            DisabledObject2.SetActive(false);
            progressCheck.completedTome = true;
        }
    }
}

