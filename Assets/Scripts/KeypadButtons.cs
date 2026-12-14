using UnityEngine;

[RequireComponent(typeof(Collider))]
public class KeypadButtons : MonoBehaviour
{
    [Tooltip("Digit sent to KeypadScript when this button is tapped. Set to a digit from 0 to 9.")]
    public char button;
}
