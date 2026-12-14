using UnityEngine;

public class SmokingBall : MonoBehaviour
{
	[SerializeField] private float emissionRate = 20f;

	private void Awake()
	{
		ParticleSystem smoke = GetComponent<ParticleSystem>();
		if (smoke == null)
			smoke = gameObject.AddComponent<ParticleSystem>();

		var main = smoke.main;
		main.loop = true;
		main.playOnAwake = true;
		main.startLifetime = 2f;
		main.startSpeed = 0.4f;
		main.startSize = 0.35f;
		main.startColor = new Color(Color.gray.r, Color.gray.g, Color.gray.b, 0.45f);
		main.gravityModifier = -0.05f;

		var emission = smoke.emission;
		emission.rateOverTime = emissionRate;

		var shape = smoke.shape;
		shape.shapeType = ParticleSystemShapeType.Sphere;
		shape.radius = 0.1f;

		smoke.Play();
	}
}