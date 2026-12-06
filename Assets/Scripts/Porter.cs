using UnityEngine;

public class Porter : MonoBehaviour
{
    public Transform target;
    void OnTriggerEnter(Collider other)
    {
        if (target==null) {return;}
        Debug.Log(other.gameObject.name + " entered the trigger");
        if (other.gameObject.CompareTag("Player")){
            other.gameObject.transform.position = target.position;
        }
    }
}
