using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class KeypadScript : MonoBehaviour
{
    public bool opened;
    public Text SafeCode;
    public string Digits;
    public Text EntryDisplay;
    public Camera playerCamera;
    public Light[] indicatorLights;
    public GameObject objectToActivate;
    public float wrongCodeDelay = 2f;

    private Color[] originalLightColors;
    private bool resetting;

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (indicatorLights != null)
        {
            originalLightColors = new Color[indicatorLights.Length];
            for (int i = 0; i < indicatorLights.Length; i++)
            {
                if (indicatorLights[i] != null)
                    originalLightColors[i] = indicatorLights[i].color;
            }
        }

        if (objectToActivate != null)
            objectToActivate.SetActive(false);

        UpdateEntryDisplay();
    }

    private void Update()
    {
        if (opened || resetting || playerCamera == null || !Input.GetMouseButtonDown(0))
            return;

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
            PressButton(hit.collider.gameObject.name);
    }

    // Name each keypad button collider with its digit (0 through 9).
    public void PressButton(string buttonName)
    {
        if (opened || resetting || string.IsNullOrEmpty(buttonName))
            return;

        int value = -1;
        foreach (char character in buttonName)
        {
            if (character >= '0' && character <= '9')
            {
                value = character - '0';
                break;
            }
        }

        if (value < 0)
            return;

        string correctCode = SafeCode == null ? string.Empty : SafeCode.text.Trim();
        int maxDigits = Mathf.Min(4, indicatorLights == null ? 4 : indicatorLights.Length);
        if (correctCode.Length == 0 || (Digits != null && Digits.Length >= maxDigits) ||
            (Digits != null && Digits.Length >= correctCode.Length))
            return;

        Digits = (Digits ?? string.Empty) + value.ToString();
        SetLightColor(Digits.Length - 1, Color.yellow);
        UpdateEntryDisplay();

        if (Digits.Length == correctCode.Length)
        {
            if (Digits == correctCode)
                Unlock();
            else
                StartCoroutine(ResetAfterWrongCode());
        }
    }

    private void Unlock()
    {
        opened = true;
        SetAllLights(Color.green);
        if (objectToActivate != null)
            objectToActivate.SetActive(true);
    }

    private IEnumerator ResetAfterWrongCode()
    {
        resetting = true;
        SetAllLights(Color.red);
        yield return new WaitForSeconds(wrongCodeDelay);

        Digits = string.Empty;
        UpdateEntryDisplay();
        RestoreLightColors();
        resetting = false;
    }

    private void UpdateEntryDisplay()
    {
        if (EntryDisplay != null)
            EntryDisplay.text = Digits;
    }

    private void SetLightColor(int index, Color color)
    {
        if (indicatorLights != null && index >= 0 && index < indicatorLights.Length && indicatorLights[index] != null)
            indicatorLights[index].color = color;
    }

    private void SetAllLights(Color color)
    {
        if (indicatorLights == null)
            return;

        for (int i = 0; i < indicatorLights.Length; i++)
            SetLightColor(i, color);
    }

    private void RestoreLightColors()
    {
        if (indicatorLights == null || originalLightColors == null)
            return;

        for (int i = 0; i < indicatorLights.Length; i++)
        {
            if (indicatorLights[i] != null)
                indicatorLights[i].color = originalLightColors[i];
        }
    }

}
