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
        Transform touchedObject = other.transform.root;

        if (smokingBall != null && touchedObject.gameObject == smokingBall)
        {
            if (sound != null)
                sound.Play();

            if (objectToDeactivate != null && objectToActivate != null)
            {
                objectToActivate.transform.SetPositionAndRotation(
                    objectToDeactivate.transform.position,
                    objectToDeactivate.transform.rotation);
            }

            if (objectToDeactivate != null)
                objectToDeactivate.SetActive(false);

            if (objectToActivate != null)
                objectToActivate.SetActive(true);

            return;
        }

        if (teleportDestination != null)
            touchedObject.position = teleportDestination.position;
    }
}
