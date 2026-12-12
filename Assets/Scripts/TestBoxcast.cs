using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestBoxcast : MonoBehaviour
{

    void OnDrawGizmos() //Detect 3D object
    {


        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit = Physics.BoxCast(transform.position, boxcastSize, -(transform.forward), out hit, transform.rotation, 10f);
        if(isHit)
        {
            Debug.Log("hited");
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position,-transform.forward*hit.distance);
            Gizmos.DrawWireCube(transform.position + -(transform.forward) * hit.distance, boxcastSize);
        }
    }
}
