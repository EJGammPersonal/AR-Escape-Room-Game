using System.Collections;
using UnityEngine;

public class FlashingLights : MonoBehaviour
{
	[SerializeField] private float intensity = 2f;
	[SerializeField] private float steadyDuration = 4.5f;
	[SerializeField] private float flickerDuration = 2f;
	[SerializeField] private float minFlickerInterval = 0.15f;
	[SerializeField] private float maxFlickerInterval = 0.6f;

	private Light lightSource;

	private void Awake()
	{
		lightSource = GetComponent<Light>();
		if (lightSource == null)
			lightSource = gameObject.AddComponent<Light>();

		lightSource.color = Color.yellow;
		lightSource.intensity = intensity;
	}

	private void OnEnable()
	{
		StartCoroutine(FlashLoop());
	}

	private IEnumerator FlashLoop()
	{
		while (true)
		{
			lightSource.enabled = true;
			yield return new WaitForSeconds(steadyDuration);

			float flickerEndTime = Time.time + flickerDuration;
			while (Time.time < flickerEndTime)
			{
				float interval = Random.Range(minFlickerInterval, maxFlickerInterval);
				lightSource.enabled = !lightSource.enabled;
				yield return new WaitForSeconds(interval);
			}

			lightSource.enabled = true;
		}
	}
}
