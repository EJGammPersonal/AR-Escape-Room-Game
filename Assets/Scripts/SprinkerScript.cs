using UnityEngine;

public class SprinkerScript : MonoBehaviour
{
    [SerializeField] private GameObject smokingBall;
    [SerializeField] private AudioSource sound;
    [SerializeField] private GameObject objectToDeactivate;
    [SerializeField] private GameObject objectToActivate;
    [SerializeField] private Transform teleportDestination;
 
    private void OnTriggerEnter(Collider other)
    {
        if (smokingBall == null)
        {
            return;
        }

        if (other.gameObject != smokingBall && !other.transform.IsChildOf(smokingBall.transform))
        {
            if (teleportDestination != null)
            {
                other.transform.SetPositionAndRotation(
                    teleportDestination.position,
                    teleportDestination.rotation);
            }

            return;
        }

        if (sound != null)
        {
            sound.Play();
        }

        if (objectToDeactivate != null && objectToActivate != null)
        {
            objectToActivate.transform.SetPositionAndRotation(
                objectToDeactivate.transform.position,
                objectToDeactivate.transform.rotation);
        }

        if (objectToDeactivate != null)
        {
            objectToDeactivate.SetActive(false);
        }

        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
        }
    }
}
