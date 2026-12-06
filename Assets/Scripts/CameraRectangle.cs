using UnityEngine;

public class CameraRectangle : MonoBehaviour, ICameraCustomDrag
{
    
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnCurrentDrag()
    {
        rectTransform.position = Input.mousePosition;
        ClampPosition();
    }

    private void ClampPosition()
    {
        Vector2 apos = rectTransform.anchoredPosition;
        float xpos = apos.x;
        xpos = Mathf.Clamp(xpos, 0 - Screen.width/2 - rectTransform.sizeDelta.x/2, Screen.width/2);
        apos.x = xpos;

        float ypos = apos.y;
        ypos = Mathf.Clamp(ypos, 0 - Screen.height/2, Screen.height/2);
        apos.y = ypos;

        rectTransform.anchoredPosition = apos;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
