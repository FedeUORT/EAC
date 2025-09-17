using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastVision : MonoBehaviour
{
    [SerializeField] Vector3 rayOrigin;
    [SerializeField] Transform sightOrigin;
    [SerializeField] float rayDistance;
    
    void Start()
    {
            
    }

    void Update()
    {
        RaycastHit hit;
        Ray ray = new Ray(sightOrigin.position, sightOrigin.position + sightOrigin.forward);
        if (Physics.Raycast(sightOrigin.position, sightOrigin.forward, out hit, rayDistance))
        {
            Debug.Log(hit.collider.gameObject.name);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(sightOrigin.position, sightOrigin.position + sightOrigin.forward * rayDistance);
    }
}
