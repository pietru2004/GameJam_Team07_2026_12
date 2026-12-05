using UnityEngine;

public class MouseXRotator : MonoBehaviour
{
    public PlayerSettings settings;
    public CursorLocker cursorLocker;

    void Update()
    {
        if (cursorLocker!=null&&!cursorLocker.IsLocked) return;
        transform.Rotate(0f, Input.GetAxis("Mouse X") * ((settings!=null) ? settings.mouseXSensitivity : 2) * Time.deltaTime, 0f);
    }
}
