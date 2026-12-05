using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField]public string name = "1";

    private bool canSpeak = true;
    private bool playerDetected = false;
    public void OnTiggerEnter3D(Collision other)
    {
        if (canSpeak)
        {
            if (other.collider.CompareTag("Player")) {
             playerDetected = true;
            }
        }
    }
    public void OnTriggerExit(Collider other)
    {
        playerDetected = false;
    }
    void Update()
    {
        if (playerDetected && Input.GetKeyDown(KeyCode.E)) {
            Interact();
        }
    }    
    public void Interact() {

    }
}
