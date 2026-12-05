using UnityEngine;

public class PlayerSettings : MonoBehaviour {
    [Header("Mouse")]
    public float mouseXSensitivity = 2f;
    public float mouseYSensitivity = 2f;
    public float minPitch = -85f;
    public float maxPitch = 85f;

    [Header("Cursor")]
    public bool useTabInsteadOfEsc = true;
}
