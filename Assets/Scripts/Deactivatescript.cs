using UnityEngine;

public class Deactivatescript : MonoBehaviour
{
    public GameObject objectToDeactivate;
    private void Awake()
    {
        if (objectToDeactivate == null)
        {
            return;
        }

        objectToDeactivate.SetActive(false);
    }
}
