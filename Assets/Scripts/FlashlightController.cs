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
    Light flashlight;
    Collider lightCollider;

    void Start()
    {
        flashlight = this.gameObject.GetComponent<Light>();
        lightCollider = this.gameObject.GetComponent<Collider>();
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger hit: " + other.name + " tag: " + other.tag);
        if (other.gameObject.layer == 7)
            other.gameObject.GetComponent<EnemyScript>().touchedLight();
    }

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
            flashlight.enabled = true;
            lightCollider.enabled = true;
            Debug.Log("Flashing");
            yield return new WaitForSeconds(ActiveTime);
            flashlight.enabled = false;
            lightCollider.enabled = false;
            yield return new WaitForSeconds(Cooldown);
            ableToFlash = true;
        }
        else
            Debug.Log("Flashlight Cooldown");
    }
}
