using UnityEngine;
using TMPro;

public class CodeGenerationScript : MonoBehaviour
{
        public GameObject SafeCodeText;
        public TMP_Text SafeText;
        public int SafeInt;
        public int SafeCode;

    public void Awake()
    {
        SafeText = SafeCodeText.GetComponent<TMP_Text>();
        SafeInt = Random.Range(1000, 10000);
        SafeText.text = $"{SafeInt}";
        SafeCode = SafeInt;
    }

    public int GetGeneratedCode()
    {
        return SafeCode;
    }
}
