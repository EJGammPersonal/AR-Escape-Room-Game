using System.Collections.Generic;
using UnityEngine;

public class SkullyLines : MonoBehaviour
{
	[SerializeField] private AudioSource audioSource;
	[SerializeField] private string shelfTag = "Shelf";
	[SerializeField] private AudioClip shelfSound;
	[SerializeField] private string bedTag = "Bed";
	[SerializeField] private AudioClip bedSound;
	[SerializeField] private string holeTag = "Hole";
	[SerializeField] private AudioClip holeSound;
	[SerializeField] private string toiletTag = "Toilet";
	[SerializeField] private AudioClip toiletSound;
	[SerializeField] private string posterTag = "Poster";
	[SerializeField] private AudioClip posterSound;
	[SerializeField] private string cauldronTag = "Cauldron";
	[SerializeField] private AudioClip cauldronSound;
	[SerializeField] private string magazineTag = "Magazine";
	[SerializeField] private AudioClip magazineSound;
	[SerializeField] private string shockTag = "Shock";
	[SerializeField] private AudioClip shockSound;
    [SerializeField] private string crystalBallTag = "CrystalBall";
	[SerializeField] private AudioClip crystalBallSound;
    [SerializeField] private string eyeTag = "Eye";
	[SerializeField] private AudioClip eyeSound;
    [SerializeField] private string shovelTag = "Shovel";
	[SerializeField] private AudioClip shovelSound;

	private readonly Dictionary<GameObject, HashSet<string>> playedObjectLines =
		new Dictionary<GameObject, HashSet<string>>();

	private void OnCollisionEnter(Collision collision)
	{
		PlaySkullLine(collision.gameObject);
	}

	private void OnTriggerEnter(Collider other)
	{
		PlaySkullLine(other.gameObject);
	}

	private void PlaySkullLine(GameObject other)
	{
		PlayObjectLine(other, shelfTag, shelfSound);
		PlayObjectLine(other, bedTag, bedSound);
		PlayObjectLine(other, holeTag, holeSound);
		PlayObjectLine(other, toiletTag, toiletSound);
		PlayObjectLine(other, posterTag, posterSound);
		PlayObjectLine(other, cauldronTag, cauldronSound);
		PlayObjectLine(other, shockTag, shockSound);
        PlayObjectLine(other, crystalBallTag, crystalBallSound);
        PlayObjectLine(other, shovelTag, shovelSound);
        PlayObjectLine(other, eyeTag, eyeSound);
		PlayObjectLine(other, magazineTag, magazineSound);
	}

	private void PlayObjectLine(GameObject other, string objectTag, AudioClip clip)
	{
		if (other == null || clip == null || string.IsNullOrEmpty(objectTag))
			return;

		// The collider may be on a child while the configured tag is on its parent.
		Transform taggedTransform = other.transform;
		while (taggedTransform != null && !taggedTransform.CompareTag(objectTag))
			taggedTransform = taggedTransform.parent;

		if (taggedTransform == null)
			return;

		GameObject taggedObject = taggedTransform.gameObject;

		if (!playedObjectLines.TryGetValue(taggedObject, out HashSet<string> playedTags))
		{
			playedTags = new HashSet<string>();
			playedObjectLines.Add(taggedObject, playedTags);
		}

		if (!playedTags.Add(objectTag))
			return;

		if (audioSource != null)
			audioSource.PlayOneShot(clip);
		else
			AudioSource.PlayClipAtPoint(clip, transform.position);
	}

	// Connect this public method to the pickup object's UnityEvent, or call it
	// from the pickup script after the object is successfully picked up

	
}
