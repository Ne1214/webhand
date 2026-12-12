using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    void Start()
    {
        Application.targetFrameRate = 60;
    }
    bool draging = false;
    public Texture2D hand, drag, arrow;
    private void OnMouseDown()
    {
        draging = true;
        Cursor.SetCursor(drag, Vector2.zero, CursorMode.Auto);
    }
    private void OnMouseDrag()
    {
        if(draging)
            Cursor.SetCursor(drag, Vector2.zero, CursorMode.Auto);
    }
    private void OnMouseUp()
    {
        if (draging)
            Cursor.SetCursor(hand, Vector2.zero, CursorMode.Auto);
    }
    private void OnMouseEnter()
    {
        draging = true;
        Cursor.SetCursor(hand, Vector2.zero, CursorMode.Auto);
    }
    private void OnMouseExit()
    {
        draging = false;
        Cursor.SetCursor(arrow, Vector2.zero, CursorMode.Auto);
    }
}
