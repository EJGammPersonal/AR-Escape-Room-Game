using UnityEngine;

public class Deactivatescript : MonoBehaviour
{
    public GameObject objectToDeactivate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    

    // Update is called once per frame
    public void Awake()
    {
        objectToDeactivate.SetActive(false);
    }
}
