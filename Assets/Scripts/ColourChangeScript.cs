using UnityEngine;

public class ColourChangeScript : MonoBehaviour
{
    public GameObject CauldronPot;
    public bool RedAdd;
    public bool BlueAdd;
    public bool YellowAdd;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.CompareTag("Red"))
            {   
                Debug.Log("Red Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(255, 0, 0);
            }
        if(collider.gameObject.CompareTag("Green"))
            {   
                Debug.Log("Green Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(0, 255, 0);
                RedAdd = false;
                BlueAdd = false;
                YellowAdd = false;
            }
        if(collider.gameObject.CompareTag("Blue") && (RedAdd = true))
            {   
                Debug.Log("Blue Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(255, 0, 255);
                BlueAdd = true;
            }
        else if(collider.gameObject.CompareTag("Blue") && (RedAdd = false))
            {
                CauldronPot.GetComponent<Renderer>().material.color = new Color(10, 10, 10);
                BlueAdd = false;
                YellowAdd = false;
            }
            
        if(collider.gameObject.CompareTag("Yellow") && (RedAdd = true) && (BlueAdd = true))
            {   
                Debug.Log("Yellow Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(150, 50, 25);
            }
        else if(collider.gameObject.CompareTag("Yellow") && (RedAdd = false) && (BlueAdd = true) || (RedAdd = false) && (BlueAdd = false))
            {
                CauldronPot.GetComponent<Renderer>().material.color = new Color(10, 10, 10);
                RedAdd = false;
                BlueAdd = false;
                YellowAdd = false;
            }
    }
}
