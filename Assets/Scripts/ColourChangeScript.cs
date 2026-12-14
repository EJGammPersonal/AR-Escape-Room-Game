using UnityEngine;

public class ColourChangeScript : MonoBehaviour
{
    public GameObject CauldronPot;
    public bool RedAdd;
    public bool BlueAdd;
    public bool YellowAdd;
    public GameObject CorrosiveVial;
    public ProgressCheck progressCheck;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.CompareTag("Red"))
        {
            Debug.Log("Red Added");
            CauldronPot.GetComponent<Renderer>().material.color = Color.red;
            RedAdd = true;
            BlueAdd = false;
            YellowAdd = false;
            CorrosiveVial.SetActive(false);
        }
        else if (collider.gameObject.CompareTag("Blue") && RedAdd && !BlueAdd)
        {
            Debug.Log("Blue Added");
            CauldronPot.GetComponent<Renderer>().material.color = Color.magenta;
            BlueAdd = true;
        }
        else if (collider.gameObject.CompareTag("Yellow") && RedAdd && BlueAdd && !YellowAdd)
        {
            Debug.Log("Yellow Added");
            CauldronPot.GetComponent<Renderer>().material.color = new Color(0.59f, 0.20f, 0.10f);
            YellowAdd = true;
            CorrosiveVial.SetActive(true);
            progressCheck.potionCrafted = true;
        }
        else if (collider.gameObject.CompareTag("Green"))
        {
            Debug.Log("Green Added");
            CauldronPot.GetComponent<Renderer>().material.color = Color.green;
            RedAdd = false;
            BlueAdd = false;
            YellowAdd = false;
            CorrosiveVial.SetActive(false);
        }
    }
}
