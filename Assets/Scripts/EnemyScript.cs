using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public bool hasBeenLit = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void touchedLight() {
        hasBeenLit = true;
    }
}
