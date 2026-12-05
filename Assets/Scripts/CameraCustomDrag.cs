using UnityEngine;
using UnityEngine.EventSystems;


public interface ICameraCustomDrag
{
    void OnCurrentDrag();
}


public class CameraCustomDrag : MonoBehaviour, IDragHandler
{
    
    [SerializeField] GameObject objectToInteractWith;

    private ICameraCustomDrag onDrag;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        onDrag = objectToInteractWith.GetComponent<ICameraCustomDrag>();
    }

    public void OnDrag(PointerEventData eventData)
    {
        onDrag.OnCurrentDrag();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
