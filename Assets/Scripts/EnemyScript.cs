using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    bool hasBeenLit = false;
    public bool chasing;
    [SerializeField]
    float speed;
    Vector3 startPos;
    GameObject player;
    Rigidbody body;
    void Start()
    {
        //this requieres Exact Player name - might have to change it for release
        player = GameObject.Find("PlayerCapsule");
        startPos = gameObject.transform.position;
        body = GetComponent<Rigidbody>();
        
    }

    void Update()
    {
        if (chasing) {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }
        else {}
    }
    public void touchedLight() {
        hasBeenLit = true;
    }
}
