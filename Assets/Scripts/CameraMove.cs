using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    private float cameraSpeed = 1.5f;
    private Vector3 lastMousePosition;
    private float CamX,CamY;
    private float minX, maxX, minY, maxY;
    void Start()
    {
        CamX = transform.position.x;
        CamY = transform.position.y;
        minX = CamX - 15;
        maxX = CamX + 15;
        minY = CamY - 15;
        maxY = CamY + 15;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            lastMousePosition = Input.mousePosition;
        }
        if (Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            float moveHorizontal = delta.x * cameraSpeed * Time.deltaTime;
            float moveVertical = delta.y * cameraSpeed * Time.deltaTime;


            Vector3 targetPosition = transform.position + new Vector3(-moveHorizontal, -moveVertical, 0);
            float clampedX = Mathf.Clamp(targetPosition.x, minX, maxX);
            float clampedY = Mathf.Clamp(targetPosition.y, minY, maxY);
            targetPosition = new Vector3(clampedX, clampedY, targetPosition.z);
            transform.position = targetPosition;

            lastMousePosition = Input.mousePosition;
        }
    }
}
