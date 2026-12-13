using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class ActivateScript : MonoBehaviour
{
	[SerializeField] private GameObject objectToActivate;
	[SerializeField] private float activeSeconds = 3f;

	private Renderer targetRenderer;
	private Coroutine resetRoutine;

	private void Awake()
	{
		targetRenderer = GetComponent<Renderer>();
		SetColor(Color.red);

		if (objectToActivate != null)
			objectToActivate.SetActive(false);
	}

	private void Update()
	{
		Touchscreen touchscreen = Touchscreen.current;
		if (touchscreen != null)
		{
			foreach (UnityEngine.InputSystem.Controls.TouchControl touch in touchscreen.touches)
			{
				if (touch.press.wasPressedThisFrame)
					TryActivateAt(touch.position.ReadValue());
			}
		}

		Mouse mouse = Mouse.current;
		if (mouse != null && mouse.leftButton.wasPressedThisFrame)
			TryActivateAt(mouse.position.ReadValue());
	}

	private void TryActivateAt(Vector2 screenPosition)
	{
		Camera arCamera = Camera.main;
		if (arCamera == null)
			return;

		Ray ray = arCamera.ScreenPointToRay(screenPosition);
		if (Physics.Raycast(ray, out RaycastHit hit) &&
			hit.collider.GetComponentInParent<ActivateScript>() == this)
		{
			if (resetRoutine != null)
				StopCoroutine(resetRoutine);

			resetRoutine = StartCoroutine(ActivateForAWhile());
		}
	}

	private IEnumerator ActivateForAWhile()
	{
		SetColor(Color.green);
		if (objectToActivate != null)
			objectToActivate.SetActive(true);

		yield return new WaitForSeconds(activeSeconds);

		if (objectToActivate != null)
			objectToActivate.SetActive(false);
		SetColor(Color.red);
		resetRoutine = null;
	}

	private void SetColor(Color color)
	{
		if (targetRenderer != null)
			targetRenderer.material.color = color;
	}
}
