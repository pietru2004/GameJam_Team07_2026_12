using UnityEngine;

public class CursorLocker : MonoBehaviour
{
    public PlayerSettings settings;

    public bool IsLocked { get; private set; }

    void Start()
    {
        IsLocked = true;
        SetCursor();
    }

    void Update()
    {
        bool key = (settings!=null&&settings.useTabInsteadOfEsc) ? Input.GetKeyDown(KeyCode.Tab) : Input.GetKeyDown(KeyCode.Escape);
        if (key)
        {
            IsLocked = !IsLocked;
            SetCursor();
        }
    }

    void SetCursor()
    {
        Cursor.lockState = IsLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !IsLocked;
    }
}
