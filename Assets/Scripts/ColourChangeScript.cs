using UnityEngine;

public class ColourChangeScript : MonoBehaviour
{
    public GameObject CauldronPot;
    public bool RedAdd;
    public bool BlueAdd;
    public bool YellowAdd;
    public GameObject CorrosiveVial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void OnTriggerEnter(Collider collider)
    {
        if(collider.gameObject.CompareTag("Red") && RedAdd == false)
            {   
                Debug.Log("Red Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(255, 0, 0);
                RedAdd = true;
            }
        if(collider.gameObject.CompareTag("Green"))
            {   
                Debug.Log("Green Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(0, 255, 0);
                RedAdd = false;
                BlueAdd = false;
                YellowAdd = false;
            }
        if(collider.gameObject.CompareTag("Blue") && (RedAdd = true) && (BlueAdd = false))
            {   
                Debug.Log("Blue Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(255, 0, 255);
                BlueAdd = true;
            }
        else if(collider.gameObject.CompareTag("Blue") && (RedAdd = false))
            {
                CauldronPot.GetComponent<Renderer>().material.color = new Color(0, 0, 255);
                RedAdd = false;
                BlueAdd = false;
                YellowAdd = false;
            }
            
        if(collider.gameObject.CompareTag("Yellow") && (RedAdd = true) && (BlueAdd = true) && (YellowAdd = false))
            {   
                Debug.Log("Yellow Added");
                CauldronPot.GetComponent<Renderer>().material.color = new Color(150, 50, 25);
                YellowAdd = true;
                CorrosiveVial.SetActive(true);
            }
        else if(collider.gameObject.CompareTag("Yellow") && (RedAdd = false) && (BlueAdd = true) || (RedAdd = false) && (BlueAdd = false))
            {
                CauldronPot.GetComponent<Renderer>().material.color = new Color(255, 255, 10);
                RedAdd = false;
                BlueAdd = false;
                YellowAdd = false;
            }
    }
}
