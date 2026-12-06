using UnityEngine;

public class ShowCameraLens : MonoBehaviour
{
    
    public GameObject cameraLens;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cameraLens.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            cameraLens.SetActive(!cameraLens.activeSelf);
        }
    }
}
