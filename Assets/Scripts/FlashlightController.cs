using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightController : MonoBehaviour
{
    [SerializeField]
    float ActiveTime;
    [SerializeField]
    float Cooldown;
    bool ableToFlash = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButton("Flash"))
        {
            StartCoroutine(FlashlightOn());
        }
    }
    private IEnumerator FlashlightOn() {
        if (ableToFlash)
        {
            ableToFlash = false;
            this.gameObject.GetComponent<Light>().enabled = true;
            Debug.Log("Flashing");
            yield return new WaitForSeconds(ActiveTime);
            this.gameObject.GetComponent<Light>().enabled = false;
            yield return new WaitForSeconds(Cooldown);
            ableToFlash = true;
        }
        else
            Debug.Log("Flashlight Cooldown");
    }
}
