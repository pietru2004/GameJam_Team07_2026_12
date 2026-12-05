using UnityEngine;

public class MouseYRotator : MonoBehaviour
{
    public PlayerSettings settings;
    public CursorLocker cursorLocker;

    private float pitch;

    void Update()
    {
        if (cursorLocker!=null&&!cursorLocker.IsLocked) return;
        pitch -= Input.GetAxis("Mouse Y") * ((settings!=null) ? settings.mouseYSensitivity : 2) * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, (settings!=null) ? settings.minPitch : -85, (settings!=null) ? settings.maxPitch : 85);
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
