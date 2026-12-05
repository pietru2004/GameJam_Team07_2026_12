using UnityEngine;

public class MoveTowardPos : MonoBehaviour
{
    public float speed = 1f;

    public Transform objectTransform;
    public Transform targetTransform;

    void Update()
    {
        if (objectTransform==null || targetTransform==null){
            return;
        }

        float tspeed = Vector3.Distance(objectTransform.position,targetTransform.position)*Mathf.Max(speed,1);
        objectTransform.position=Vector3.MoveTowards(objectTransform.position,targetTransform.position,Time.deltaTime*tspeed);
    }
}
