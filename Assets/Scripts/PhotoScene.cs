using UnityEngine;

public class PhotoScene : MonoBehaviour
{
    
    public photos photoToDo;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 3)
            other.gameObject.GetComponent<PhotoScript>().selectedPhoto = photoToDo;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 3)
            other.gameObject.GetComponent<PhotoScript>().selectedPhoto = photos.none;
    }
}
