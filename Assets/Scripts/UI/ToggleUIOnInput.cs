using UnityEngine;

public class ToggleUIOnInput : MonoBehaviour
{
    public GameObject uiPanel;
    public string buttonName = "Submit";

    void Update()
    {
        if (Input.GetButtonDown(buttonName))
        {
            uiPanel.SetActive(!uiPanel.activeSelf);
        }
    }
}
