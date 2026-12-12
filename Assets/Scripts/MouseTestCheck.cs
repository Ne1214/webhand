using UnityEngine;
using Photon.Pun;

public class DragObject : MonoBehaviourPun
{
    private bool isDragging = false;

    void OnMouseDown()
    {
        photonView.RequestOwnership();
        isDragging = true;
    }

    void OnMouseUp()
    {
        // 當玩家鬆開滑鼠左鍵時，停止拖動
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            // 取得滑鼠位置
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = Camera.main.WorldToScreenPoint(transform.position).z;

            // 將滑鼠位置轉換為世界座標
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);

            // 更新物件位置
            transform.position = worldPosition;
        }
    }
}