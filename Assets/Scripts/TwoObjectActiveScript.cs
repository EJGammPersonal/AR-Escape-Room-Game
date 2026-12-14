using UnityEngine;

public class TwoObjectActiveScript : MonoBehaviour
{
    public GameObject MainObject;
    public GameObject DisabledObject;
    public GameObject ActivatedObject;
    public GameObject ActivatedObject2;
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
            ActivatedObject2.SetActive(true);
            progressCheck.eyeBlinded = true;
            progressCheck.doorPrismOpen = true;

        }
    }
}