using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mouseDragMove : MonoBehaviour
{
    private bool isDragging;
    private Vector3 lastMousePosition;
    private RaycastHit hit;
    private Renderer render;
    void Start()
    {
        render = GetComponent<Renderer>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                lastMousePosition = Input.mousePosition;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector3 currentMousePosition = Input.mousePosition;
            Vector3 delta = currentMousePosition - lastMousePosition;
            lastMousePosition = currentMousePosition;

            hit.transform.position += delta * 0.1f;
        }
    }
}
