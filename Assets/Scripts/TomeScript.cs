using UnityEngine;

public class TomeScript : MonoBehaviour
{
    public GameObject MainObject;
    public GameObject DisabledObject;
    public GameObject ActivatedObject;
    public Deactivatescript deactivatescript;
    public ProgressCheck progressCheck;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == MainObject)
        {
            Debug.Log("DirtScriptTriggered");
            Destroy(MainObject);
            DisabledObject.SetActive(false);
            ActivatedObject.SetActive(true);
            progressCheck.completedTome = true;
        }
    }
}