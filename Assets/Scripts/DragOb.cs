using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DragOb : MonoBehaviour
{
    public Toggle isX, isY;
    private float lastMouseX, lastMouseY;
    private Vector3 mOffsetX, mOffsetY, mOffset;
    private float mZCoord;
    float x, y;
    void Start()
    {
        x = transform.position.x;
        y = transform.position.y;
        isX = GameObject.Find("isX").GetComponent<Toggle>();
        isY = GameObject.Find("isY").GetComponent<Toggle>();
    }
    private void Update()
    {
        Vector3 currentPosition = transform.position;
        currentPosition.x = Mathf.Clamp(currentPosition.x, x, x + 20);
        currentPosition.y = Mathf.Clamp(currentPosition.y, y -20, y + 20);
        transform.position = currentPosition;
    }
    void OnMouseDown()
    {
        lastMouseX = Input.mousePosition.x;
        lastMouseY = Input.mousePosition.y;
        mZCoord = Camera.main.WorldToScreenPoint(gameObject.transform.position).z;
        mOffsetX = gameObject.transform.position - GetMouseAsWorldPointX();
        mOffsetY = gameObject.transform.position - GetMouseAsWorldPointY();
        mOffset = gameObject.transform.position - GetMouseAsWorldPoint();
    }
    private Vector3 GetMouseAsWorldPointX()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.y= transform.position.y;
        mousePoint.z = mZCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
    private Vector3 GetMouseAsWorldPointY()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.x = transform.position.x;
        mousePoint.z = mZCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
    private Vector3 GetMouseAsWorldPoint()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = mZCoord;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }
    void OnMouseDrag()
    {
        float deltaX = Input.mousePosition.x - lastMouseX;
        float deltaY = Input.mousePosition.y - lastMouseY;

        lastMouseX = Input.mousePosition.x;
        lastMouseY = Input.mousePosition.y;

        if (isY.isOn && !isX.isOn)
           transform.position = GetMouseAsWorldPointX() + mOffsetX;
        else if (isX.isOn && !isY.isOn)
           transform.position = GetMouseAsWorldPointY() + mOffsetY;
        else if (isX.isOn && isY.isOn)
           transform.position = transform.position;
        else
           transform.position = GetMouseAsWorldPoint() + mOffset;           
    }
}
