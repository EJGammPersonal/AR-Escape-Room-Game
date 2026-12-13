using UnityEngine;

public class CodeGenerationScript : MonoBehaviour
{
        public GameObject SafeCodeText;
        public TMPro.TMP_Text SafeText;
        public int SafeInt;
        public int SafeCode;

    public void Awake()
    {
        SafeText = SafeCodeText.GetComponent<TMPro.TMP_Text>();
        SafeInt = Random.Range(1000, 10000);
        SafeText.text = $"{SafeInt}";
        SafeCode = SafeInt;
    }

    public int GetGeneratedCode()
    {
        return SafeCode;
    }
}
