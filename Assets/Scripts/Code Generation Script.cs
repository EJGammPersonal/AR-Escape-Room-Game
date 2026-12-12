using UnityEngine;
using UnityEngine.UI;

public class CodeGenerationScript : MonoBehaviour
{
        public GameObject SafeCodeText;
        public Text SafeText;
        public int SafeInt;
        public int SafeCode;

    public void Awake()
    {
        SafeInt = Random.Range(1, 1000);
        SafeText.text = $"{SafeInt}";
        SafeCode = SafeInt;
    }
}
