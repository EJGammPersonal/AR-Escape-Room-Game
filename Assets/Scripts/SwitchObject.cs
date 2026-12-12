using UnityEngine;

public class SwitchObject : MonoBehaviour
{
    public GameObject CrystalBall;
    public GameObject Bulb;
    public GameObject Bulball;
    public GameObject SafeCode;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == CrystalBall)
        {
            Debug.Log("Crystal Ball Added");
            Destroy(Bulb);
            Destroy(CrystalBall);
            Bulball.SetActive(true);
            SafeCode.SetActive(true);
        }
    }
}
