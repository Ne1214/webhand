using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class LayerTest : MonoBehaviour
{
    private Collider col;
    private Renderer render;
    private Color original_color;
    public Toggle isX, isY;
    public Button reset_button;

    private float lastMouseX, lastMouseY;
    private float x, y;
    private int layerValue, layerMask;
    private Vector3 orign_trans;
    void Start()
    {
        render = GetComponent<Renderer>();
        col = GetComponent<Collider>();
        isX = GameObject.Find("isX").GetComponent<Toggle>();
        isY = GameObject.Find("isY").GetComponent<Toggle>();
        reset_button = GameObject.Find("Reset_Button").GetComponent<Button>();

        original_color = this.render.material.color; //get original_color
        x = transform.position.x;
        y = transform.position.y;   

        layerValue = this.gameObject.layer;
        layerMask = 1 << layerValue + 1;
        reset_button.onClick.AddListener(Button_reset);
        orign_trans = gameObject.transform.position;
        Application.targetFrameRate = 60;
    }
    void OnMouseDown()
    {
        lastMouseX = Input.mousePosition.x;
        lastMouseY = Input.mousePosition.y;
    }
    void OnMouseDrag()
    {
        render.material.color = Color.yellow;

        float deltaX = Input.mousePosition.x - lastMouseX;
        float deltaY = Input.mousePosition.y - lastMouseY;

        lastMouseX = Input.mousePosition.x;
        lastMouseY = Input.mousePosition.y;

        Vector3 movementX = new Vector3(deltaX * 0.1f, 0, 0);
        Vector3 movementY = new Vector3(0, deltaY * 0.1f, 0);

        if (transform.position.x + deltaX * 0.1f < x + 40 && transform.position.x + deltaX * 0.1f > x - 40 && CheckForColliders() && !isX.isOn)
        {
            transform.position += movementX;
        }
        if (transform.position.y + deltaY * 0.1f < y + 40 && transform.position.y + deltaY * 0.1f > y - 40 && CheckForColliders() && !isY.isOn)
        {
            transform.position += movementY;
        }


    }
    bool CheckForColliders() //Detect 3D object
    {
        Vector3 boxsize = col.bounds.size;
        Vector3 center = col.bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        for(int i=layerValue;i<=8;i++)
        {
            bool isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.forward, out hit, transform.rotation, Mathf.Infinity, 1 << i);
            if (isHit)
            {
                Debug.Log("Hit object: " + hit.collider.gameObject.name);
                Debug.Log("false");
                return false;
            }
        }
        Debug.Log("true");
        return true;
    }
    void OnDrawGizmos() //Debug(Detect 3D object)
    {
        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        Vector3 center = GetComponent<Collider>().bounds.center;
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.forward, out hit, transform.rotation, Mathf.Infinity, layerMask);
        if (isHit)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(center, -transform.forward * hit.distance);
            Gizmos.DrawWireCube(center + -transform.forward * hit.distance, boxcastSize);
        }
    }
    private void OnMouseEnter()
    {
        render.material.color = Color.yellow;
    }
    private void OnMouseExit()
    {
        render.material.color = original_color;
    }
    void Button_reset()
    {
        this.gameObject.transform.position = orign_trans;
    }
}
