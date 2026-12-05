using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public bool hasBeenLit = false;
    public bool pos1Reached = false;
    public bool chasing;
    [SerializeField]
    float speed;
    public float player_detect_range=3;
    Vector3 startPos;
    GameObject player;
    Rigidbody body;
    public Transform escapePosition1;
    public Transform escapePosition2;
    void Start()
    {
        //this requieres Exact Player name - might have to change it for release
        player = GameObject.Find("PlayerCapsule");
        startPos = gameObject.transform.position;
        body = GetComponent<Rigidbody>();
        
    }

    //assuming Idle chase and escape behavior
    void Update()
    {
        Debug.Log(Vector3.Distance(transform.position, player.transform.position));
        if (!chasing){
            chasing =  Vector3.Distance(transform.position, player.transform.position)<=player_detect_range;
        }
        if (chasing) {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, speed * Time.deltaTime);
        }
        if (hasBeenLit)
        {
            if(!pos1Reached)
                transform.position = Vector3.MoveTowards(transform.position, escapePosition1.position, speed * Time.deltaTime);
            else
                transform.position = Vector3.MoveTowards(transform.position, escapePosition2.position, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, escapePosition1.position) <= 3)
            {
                Debug.Log("Reached");
                pos1Reached = true;
            }
            
        }

    }
    public void touchedLight() {
        hasBeenLit = true;
        chasing = false; // maybe
    }
    
}
