using UnityEngine;

public class SwitchObject : MonoBehaviour
{
    public GameObject MainObject;
    public GameObject DisabledObject;
    public GameObject DisabledObject2;
    public GameObject ActivatedObject;
    public Deactivatescript deactivatescript;
    public ProgressCheck progressCheck;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == MainObject)
        {
            ActivatedObject.SetActive(true);
            Destroy(DisabledObject);
            Destroy(DisabledObject2);
            ActivatedObject.SetActive(true);
            progressCheck.crystalCode = true;
        }
    }
}
