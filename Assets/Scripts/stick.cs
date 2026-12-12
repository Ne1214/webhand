using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class stick : MonoBehaviour
{
    private float lastMouseX, lastMouseY;
    private Renderer render;
    private Color original_color;

    float x, y;
    public Toggle isX, isY;
    public Button reset_button;
    private Vector3 orign_trans;
    private bool isleft, isright, isdown, isup;
    public GameObject view;
    void Start()
    {
        render = GetComponent<Renderer>();
        original_color = this.render.material.color; //get original_color
        x = transform.position.x;
        y = transform.position.y;
        isX = GameObject.Find("isX").GetComponent<Toggle>();
        isY = GameObject.Find("isY").GetComponent<Toggle>();
        reset_button = GameObject.Find("Reset_Button").GetComponent<Button>();
        reset_button.onClick.AddListener(button_reset);
        orign_trans = gameObject.transform.position;
        isleft = isright = isdown = isup = true;
        Application.targetFrameRate = 60;
    }
    void Update()
    {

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

        if (transform.position.x + deltaX * 0.1f < x + 40 && transform.position.x + deltaX * 0.1f > x - 40 && !isX.isOn)
        {
            if (view.tag == "Right"&& !CheckForCollidersRight() && deltaX * 0.1f < 0)
            {
                isleft = isright = isdown = isup = true;
                if (view.tag == "Right" && !CheckForCollidersRight() && deltaX * 0.1f < 0)
                {

                    isright= true;
                    isleft = false;

                    isup = false;
                    isdown = false;
                }
                else
                {
                    isleft = true;

                    isup = true;
                    isdown = true;
                }
            }
            else if ((view.tag == "Left"&& !CheckForCollidersRight() && deltaX * 0.1f > 0)|| (view.tag == "Right" && !CheckForCollidersLeft() && deltaX * 0.1f < 0))
            {
                isleft = isright = isdown = isup = true;
                if ((view.tag == "Left" && !CheckForCollidersRight() && deltaX * 0.1f > 0) || (view.tag == "Right" && !CheckForCollidersLeft() && deltaX * 0.1f < 0))
                {

                    isleft = true;
                    isright = false;

                    isup = false;
                    isdown = false;
                }
                else
                {
                    isright = true;

                    isup = true;
                    isdown = true;
                }
            }
            else if (!CheckForCollidersLeft() && (view.tag == "Front" || view.tag == "Back"))
            {
                isleft = isright = isdown = isup = false;
            }

            if (!CheckForCollidersRight() && deltaY * 0.1f > 0)
            {
                isright = false;
            }
            if (!CheckForCollidersLeft() && deltaY * 0.1f < 0)
            {
                isleft = false;
            }
            if (isleft && deltaX * 0.1f < 0)
            {
                transform.position += movementX;
            }
            else if (isright && deltaX * 0.1f > 0)
            {
                transform.position += movementX;
            }

        }
        if (transform.position.y + deltaY * 0.1f < y + 100 && transform.position.y + deltaY * 0.1f > y - 100 && !isY.isOn)
        {
            if (!CheckForCollidersUp() && deltaY * 0.1f > 0)
            {
                isup = false;
            }
            if (!CheckForCollidersDown() && deltaY * 0.1f < 0)
            {
                isdown = false;
            }
            if (isup && deltaY * 0.1f > 0 && CheckForCollidersLeft())
            {
                transform.position += movementY;
            }
            else if (isdown && deltaY * 0.1f < 0 && CheckForCollidersLeft())
            {
                transform.position += movementY;
            }
        }


    }
    bool CheckForCollidersRight() //Detect 3D object
    {
        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 center = GetComponent<Collider>().bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.forward, out hit, transform.rotation, 1.5f);
        if (isHit)
        {

            Debug.Log("right false");
            return false;
        }
        Debug.Log("true");
        return true;
    }
    bool CheckForCollidersLeft() //Detect 3D object
    {
        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 center = GetComponent<Collider>().bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, transform.forward, out hit, transform.rotation, 1.5f);
        if (isHit)
        {

            Debug.Log("Left false");
            return false;
        }
        Debug.Log("true");
        return true;
    }
    bool CheckForCollidersDown() //Detect 3D object
    {
        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 center = GetComponent<Collider>().bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.up, out hit, transform.rotation, 1.5f);
        if (isHit)
        {
            Debug.Log("Down false");
            return false;
        }
        return true;
    }
    bool CheckForCollidersUp() //Detect 3D object
    {
        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 center = GetComponent<Collider>().bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, transform.up, out hit, transform.rotation, 1.5f);
        if (isHit)
        {

            Debug.Log(" up false");
            return false;
        }
        return true;
    }
    bool isOpen()
    {
        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 center = GetComponent<Collider>().bounds.center;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.forward, out hit, transform.rotation);
        if (isHit)
        {
            Debug.Log("not open");
            return false;
        }
        return true;
    }
    void OnDrawGizmos() //Debug(Detect 3D object)
    {


        Vector3 boxsize = GetComponent<Collider>().bounds.size;
        Vector3 boxcastSize = new Vector3(boxsize.x, boxsize.y, 0);
        Vector3 center = GetComponent<Collider>().bounds.center;
        RaycastHit hit;
        bool isHit = Physics.BoxCast(center, boxcastSize / 2, -transform.forward, out hit, transform.rotation);
        if (isHit)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(center, transform.forward * hit.distance);
            Gizmos.DrawWireCube(center + transform.forward * hit.distance, boxcastSize);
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
    void button_reset()
    {
        this.gameObject.transform.position = orign_trans;
    }
}
