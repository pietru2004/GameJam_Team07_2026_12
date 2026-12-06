using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class PhotoScript : MonoBehaviour
{
    [SerializeField]
    Light flashlight;
    [SerializeField]
    Collider lightCollider;
    [SerializeField]
    float activeTime;
    [SerializeField]
    float fadeOutTime;
    //a sign of my great failure
    public GameObject photo1;
    public GameObject photo2;
    public GameObject photo3;
    public GameObject photo4;

    public photos selectedPhoto;
    void Start()
    {
    }

    void Update()
    {
        if (Input.GetButton("Photo"))
        {
            StartCoroutine(DoPhoto());
        }
    }
    IEnumerator DoPhoto() {
        GameObject s = photo1;
        bool canPhoto = true;
        flashlight.enabled = true;
        lightCollider.enabled = true;
        yield return new WaitForSeconds(activeTime);
        flashlight.enabled = false;
        lightCollider.enabled = false;
        switch (selectedPhoto)
        {
            case photos.photo1: break;
            case photos.photo2: s = photo2; break;
            case photos.photo3: s = photo3; break;
            case photos.photo4: s = photo4; break;
            default:
                canPhoto = false;
                break;
        }
        if (canPhoto) {
            
            Image photoImage = s.GetComponent<Image>();
            photoImage.enabled = true;
            yield return new WaitForSeconds(fadeOutTime);
            photoImage.enabled = false; 
        }
    }
    
}
public enum photos {
photo1, photo2, photo3, photo4,none
}
