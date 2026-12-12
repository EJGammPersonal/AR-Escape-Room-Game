using UnityEngine;
namespace PhysicsPlayground
{
    

public class ActivateScript : MonoBehaviour


{
    public GameObject activatebutton;
    public GameObject objectToActivate;
    public GameObject objectToDeactivate;
    public bool activeSwitch = true;
    public float activateDelay = 2f; // Delay in seconds before the object can be activated again

    public void Update()
    {
        
    }

        public void OnTriggerEnter(Collider collision)
        {
            if(collision.gameObject.CompareTag("Transportable"))
            {
                objectToActivate.SetActive(true);
            }
        }

        public void OnTriggerExit(Collider collision)
        {
            if (collision.gameObject.CompareTag("Transportable"))
            {
                objectToActivate.SetActive(false);
            }
            
        }
    //     public void ActivateToggle()
    // {
    //     if (activeSwitch == true) 
    //     {
    //         objectToActivate.SetActive(true); 
    //         activeSwitch = false;
    //         activateDelay = Time.time + 2f;
    //     }
    //     else if (activeSwitch == false)
    //     {
    //         objectToActivate.SetActive(false);      
    //         activeSwitch = true;
    //         activateDelay = Time.time + 2f;
    //     }

    // }
}

}