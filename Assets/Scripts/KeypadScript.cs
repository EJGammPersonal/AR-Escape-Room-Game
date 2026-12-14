using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using TMPro;
public class KeypadScript : MonoBehaviour
{
	[Header("Code")]
	[SerializeField] private CodeGenerationScript codeGenerator;

	[Header("AR input")]
	[SerializeField] private Camera arCamera;
	[SerializeField] private float raycastDistance = 20f;

	[Header("Feedback")]
	[SerializeField] private Renderer[] lights = new Renderer[4];
	[SerializeField] private Color waitingColor = Color.white;
	[SerializeField] private Color pressedColor = Color.yellow;
	[SerializeField] private Color correctColor = Color.green;
	[SerializeField] private Color incorrectColor = Color.red;
	[SerializeField] private float incorrectResetDelay = 2f;
	[SerializeField] private GameObject objectToEnable;
    public ProgressCheck progressCheck;
	private string enteredCode = string.Empty;
	private int password;
	private bool isComplete;

	private void Start()
	{
		if (arCamera == null)
			arCamera = Camera.main;

		if (codeGenerator != null)
			password = codeGenerator.GetGeneratedCode();
		else
			Debug.LogError("Assign a CodeGenerationScript to the keypad.", this);

		if (objectToEnable != null)
			objectToEnable.SetActive(false);

		SetLightCount(0, waitingColor);
	}

	private void Update()
	{
		if (isComplete || arCamera == null)
			return;

		Vector2 screenPosition;
		if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
		{
			screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
		}
		else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
		{
			screenPosition = Mouse.current.position.ReadValue();
		}
		else
		{
			return;
		}

		Ray ray = arCamera.ScreenPointToRay(screenPosition);
		if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance))
		{
			KeypadButtons keypadButton = hit.collider.GetComponentInParent<KeypadButtons>();
			if (keypadButton != null)
				PressKey(keypadButton.button);
		}
	}

	private void PressKey(char key)
	{
		if (isComplete || enteredCode.Length >= 4 || key < '0' || key > '9')
			return;

		enteredCode += key;
		SetLightCount(enteredCode.Length, pressedColor);

		if (enteredCode.Length < 4)
			return;

		if (int.TryParse(enteredCode, out int enteredNumber) && enteredNumber == password)
		{
			isComplete = true;
			SetLightCount(4, correctColor);
			if (objectToEnable != null)
				objectToEnable.SetActive(true);
                progressCheck.keySpawned = true;

		}
		else
		{
			SetLightCount(4, incorrectColor);
			StartCoroutine(ResetAfterDelay());
		}
	}

	private void SetLightCount(int count, Color activeColor)
	{
		if (lights == null)
			return;

		for (int i = 0; i < lights.Length; i++)
		{
			if (lights[i] != null)
				lights[i].material.color = i < count ? activeColor : waitingColor;
		}
	}

	private IEnumerator ResetAfterDelay()
	{
		yield return new WaitForSeconds(incorrectResetDelay);
		enteredCode = string.Empty;
		SetLightCount(0, waitingColor);
	}
}