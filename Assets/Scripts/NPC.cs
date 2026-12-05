using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField]public string name = "";
    private bool canSpeak = true;
        
    void Start()
    {
        
    }
    public void OnCollisionEnter3D(Collision other)
    {
        if (canSpeak)
        {
            if (other.collider.CompareTag("Player") && Input.GetButtonDown("E")) {
            Interact();
            }
        }
    }
    public void Interact() {

    }
    void Update()
    {
        
    }
}
