using System;
using UnityEngine;

public class test : MonoBehaviour
{
    private Collider[] targets;

    void Update()
    {
        targets = Physics.OverlapSphere(transform.position, 5);
        
        foreach(Collider target in targets)
        {
            Vector3 directionToTarget = target.transform.position - transform.position;
            directionToTarget.y = 0f;
            directionToTarget.Normalize();
            float angle = Vector3.Angle(transform.forward, directionToTarget);
            Debug.Log(angle);
        }
    }
}
